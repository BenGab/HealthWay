using HealthWay.Agents.Domain;
using Microsoft.EntityFrameworkCore;

namespace HealthWay.Agents.Infrastructure.Persistence;

/// <summary>EF Core context of the patient store.</summary>
public sealed class PatientDbContext(DbContextOptions<PatientDbContext> options) : DbContext(options)
{
    public DbSet<Patient> Patients => Set<Patient>();

    public DbSet<HealthData> HealthData => Set<HealthData>();

    public DbSet<Complaint> Complaints => Set<Complaint>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PatientDbContext).Assembly);
}
