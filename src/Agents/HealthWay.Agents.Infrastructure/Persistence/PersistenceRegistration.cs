using HealthWay.Agents.Application.Patients.Commands;
using HealthWay.Agents.Application.Patients.Events;
using HealthWay.Agents.Application.Patients.Queries;
using HealthWay.Agents.Application.Persistence;
using HealthWay.Common;
using JasperFx;
using JasperFx.CodeGeneration.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;
using Wolverine;
using Wolverine.EntityFrameworkCore;
using Wolverine.Postgresql;

namespace HealthWay.Agents.Infrastructure.Persistence;

internal static class PersistenceRegistration
{
    /// <summary>PostgreSQL schema of the outbox tables, which an EF Core migration creates.</summary>
    private const string MessagingSchema = "wolverine";

    public static IHostApplicationBuilder AddPatientPersistence(this IHostApplicationBuilder builder)
    {
        builder.AddNpgsqlDataSource(ServiceNames.PatientDb);
        builder.AddQdrantClient(ServiceNames.PatientVector);

        // Singletons: they are safe to share, and each unit of work creates its own scope.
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
            options.Durability.Mode = DurabilityMode.Solo;

            // The application never changes the schema.
            options.AutoBuildMessageStorageOnStartup = AutoCreate.None;

            // Only explicit handlers: by convention AskAgentHandler would be taken for a message handler too.
            options.Discovery.DisableConventionalDiscovery()
                .IncludeType<RegisterPatientHandler>()
                .IncludeType<RegisterComplaintHandler>()
                .IncludeType<FindPatientHandler>()
                .IncludeType<SearchPatientInMemoryHandler>()
                .IncludeType<ComplaintRecordedHandler>();

            // Qdrant and Ollama clients are registered through factories, and the repositories are internal.
            options.ServiceLocationPolicy = ServiceLocationPolicy.AlwaysAllowed;

            // Only complaint indexing goes through the outbox: the durable queue stores its envelope in the same
            // transaction as the complaint. Other messages keep the in-memory defaults.
            options.LocalQueueFor<ComplaintRecorded>().UseDurableInbox();
            options.Policies.Add<ComplaintIndexingPolicy>();
        });
    }
}
