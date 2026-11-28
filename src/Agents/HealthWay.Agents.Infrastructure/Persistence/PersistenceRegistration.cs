using HealthWay.Agents.Application.Persistence;
using HealthWay.Agents.Infrastructure.Persistence.Repositories;
using HealthWay.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;

namespace HealthWay.Agents.Infrastructure.Persistence;

internal static class PersistenceRegistration
{
    public static IHostApplicationBuilder AddPatientPersistence(this IHostApplicationBuilder builder)
    {
        builder.AddNpgsqlDataSource(ServiceNames.PatientDb);

        // A factory, because the singleton agent resolves its tools from the root provider.
        builder.Services.AddDbContextFactory<PatientDbContext>((sp, options) =>
            options.UseNpgsql(sp.GetRequiredService<NpgsqlDataSource>())
                .UsePatientSeeding());

        builder.Services.AddTransient<IPatientRepository, PatientRepository>();
        builder.Services.AddTransient<IDoctorRepository, DoctorRepository>();
        builder.Services.AddTransient<IHealthDataRepository, HealthDataRepository>();

        builder.AddQdrantClient(ServiceNames.PatientVector);

        return builder;
    }
}
