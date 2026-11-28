using HealthWay.Agents.Domain;
using Microsoft.EntityFrameworkCore;

namespace HealthWay.Agents.Infrastructure.Persistence;

/// <summary>Seed data of the patient store, applied after migrating the database.</summary>
internal static class PatientDbSeeding
{
    private const string SeedDoctorName = "Dr. Anna Kovacs";

    public static DbContextOptionsBuilder UsePatientSeeding(this DbContextOptionsBuilder options) =>
        options
            // Used by the EF Core tools.
            .UseSeeding((context, _) =>
            {
                if (!context.Set<Doctor>().Any())
                {
                    context.Set<Doctor>().Add(new Doctor { DoctorName = SeedDoctorName });
                    context.SaveChanges();
                }
            })
            // Used by MigrateAsync.
            .UseAsyncSeeding(async (context, _, cancellationToken) =>
            {
                if (!await context.Set<Doctor>().AnyAsync(cancellationToken))
                {
                    context.Set<Doctor>().Add(new Doctor { DoctorName = SeedDoctorName });
                    await context.SaveChangesAsync(cancellationToken);
                }
            });
}
