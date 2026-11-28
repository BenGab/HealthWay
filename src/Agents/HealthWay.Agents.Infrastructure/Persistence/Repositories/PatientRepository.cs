using HealthWay.Agents.Application.Persistence;
using HealthWay.Agents.Domain;
using Microsoft.EntityFrameworkCore;

namespace HealthWay.Agents.Infrastructure.Persistence.Repositories;

internal sealed class PatientRepository(
    IDbContextFactory<PatientDbContext> contextFactory,
    TimeProvider timeProvider) : EditableRepository<Patient>(contextFactory), IPatientRepository
{
    protected override IQueryable<Patient> Order(IQueryable<Patient> query) =>
        query.OrderBy(p => p.PatientName);

    public async Task<IReadOnlyList<Doctor>> GetDoctorsAsync(Guid patientId, CancellationToken cancellationToken = default)
    {
        await using var context = await CreateContextAsync(cancellationToken);
        return await context.PatientDoctors
            .AsNoTracking()
            .Where(a => a.PatientId == patientId)
            .Select(a => a.Doctor!)
            .OrderBy(d => d.DoctorName)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> AssignDoctorAsync(Guid patientId, Guid doctorId, CancellationToken cancellationToken = default)
    {
        await using var context = await CreateContextAsync(cancellationToken);
        var assigned = await context.PatientDoctors
            .AnyAsync(a => a.PatientId == patientId && a.DoctorId == doctorId, cancellationToken);
        if (assigned)
        {
            return false;
        }

        context.PatientDoctors.Add(new PatientDoctor
        {
            PatientId = patientId,
            DoctorId = doctorId,
            AssignedAt = timeProvider.GetUtcNow()
        });
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> UnassignDoctorAsync(Guid patientId, Guid doctorId, CancellationToken cancellationToken = default)
    {
        await using var context = await CreateContextAsync(cancellationToken);
        var deleted = await context.PatientDoctors
            .Where(a => a.PatientId == patientId && a.DoctorId == doctorId)
            .ExecuteDeleteAsync(cancellationToken);
        return deleted > 0;
    }
}
