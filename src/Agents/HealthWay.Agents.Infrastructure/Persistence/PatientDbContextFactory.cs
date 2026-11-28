using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace HealthWay.Agents.Infrastructure.Persistence;

/// <summary>Creates the context for the EF Core tools, which run without the Aspire AppHost.</summary>
internal sealed class PatientDbContextFactory : IDesignTimeDbContextFactory<PatientDbContext>
{
    public PatientDbContext CreateDbContext(string[] args)
    {
        // No connection string: adding migrations needs none, and "database update" takes --connection.
        var builder = new DbContextOptionsBuilder<PatientDbContext>();
        builder.UseNpgsql().UsePatientSeeding();

        return new PatientDbContext(builder.Options);
    }
}
