using Microsoft.EntityFrameworkCore;

namespace HealthWay.Agents.Infrastructure.Persistence;

/// <summary>EF Core context of the patient store.</summary>
public sealed class PatientDbContext(DbContextOptions<PatientDbContext> options) : DbContext(options);
