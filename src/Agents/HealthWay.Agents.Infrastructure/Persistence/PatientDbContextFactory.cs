using HealthWay.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace HealthWay.Agents.Infrastructure.Persistence;

/// <summary>Creates the context for the EF Core tools, which do not run the application host.</summary>
internal sealed class PatientDbContextFactory : IDesignTimeDbContextFactory<PatientDbContext>
{
    public PatientDbContext CreateDbContext(string[] args)
    {
        // Aspire passes the connection string in the environment. Without one, migrations can still be added,
        // and "database update" takes --connection.
        var connectionString = new ConfigurationBuilder()
            .AddEnvironmentVariables()
            .Build()
            .GetConnectionString(ServiceNames.PatientDb);

        var builder = new DbContextOptionsBuilder<PatientDbContext>();
        builder.UseNpgsql(connectionString);

        return new PatientDbContext(builder.Options);
    }
}
