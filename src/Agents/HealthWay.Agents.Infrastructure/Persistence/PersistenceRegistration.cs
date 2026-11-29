using HealthWay.Agents.Application.Patients;
using HealthWay.Agents.Application.Persistence;
using HealthWay.Common;
using JasperFx.CodeGeneration.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;
using Wolverine;
using Wolverine.EntityFrameworkCore;
using Wolverine.ErrorHandling;
using Wolverine.Postgresql;

namespace HealthWay.Agents.Infrastructure.Persistence;

internal static class PersistenceRegistration
{
    /// <summary>PostgreSQL schema of the outbox tables, which Wolverine creates itself on startup.</summary>
    private const string MessagingSchema = "wolverine";

    public static IHostApplicationBuilder AddPatientPersistence(this IHostApplicationBuilder builder)
    {
        builder.AddNpgsqlDataSource(ServiceNames.PatientDb);
        builder.AddQdrantClient(ServiceNames.PatientVector);

        // Singletons, because the singleton agent resolves its tools from the root provider.
        builder.Services.AddSingleton<IUnitOfWorkFactory, UnitOfWorkFactory>();
        builder.Services.AddSingleton<IComplaintVectorRepository, ComplaintVectorRepository>();

        builder.AddPatientMessaging();

        return builder;
    }

    private static void AddPatientMessaging(this IHostApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString(ServiceNames.PatientDb)
            ?? throw new InvalidOperationException($"Connection string '{ServiceNames.PatientDb}' is missing.");

        // The outbox runs only while the host is started.
        builder.UseWolverine(options =>
        {
            options.Services.AddDbContextWithWolverineIntegration<PatientDbContext>(
                (sp, db) => db.UseNpgsql(sp.GetRequiredService<NpgsqlDataSource>()),
                MessagingSchema);

            options.PersistMessagesWithPostgresql(connectionString, MessagingSchema);
            options.UseEntityFrameworkCoreTransactions();
            options.Policies.UseDurableLocalQueues();
            options.Durability.Mode = DurabilityMode.Solo;

            // Only explicit handlers: by convention AskAgentHandler would be taken for a message handler too.
            options.Discovery.DisableConventionalDiscovery()
                .IncludeType<IndexComplaintHandler>();

            // Qdrant and Ollama clients are registered through factories, and the repositories are internal.
            options.ServiceLocationPolicy = ServiceLocationPolicy.AlwaysAllowed;

            // Indexing needs Ollama and Qdrant. After the last attempt the message moves to the dead letter table.
            options.Policies.OnAnyException()
                .RetryWithCooldown(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(5))
                .Then.ScheduleRetry(
                    TimeSpan.FromSeconds(30),
                    TimeSpan.FromMinutes(2),
                    TimeSpan.FromMinutes(10),
                    TimeSpan.FromHours(1));
        });
    }
}
