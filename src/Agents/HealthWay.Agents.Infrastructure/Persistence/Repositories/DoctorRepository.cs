using HealthWay.Agents.Application.Persistence;
using HealthWay.Agents.Domain;
using Microsoft.EntityFrameworkCore;

namespace HealthWay.Agents.Infrastructure.Persistence.Repositories;

internal sealed class DoctorRepository(IDbContextFactory<PatientDbContext> contextFactory)
    : EditableRepository<Doctor>(contextFactory), IDoctorRepository
{
    protected override IQueryable<Doctor> Order(IQueryable<Doctor> query) =>
        query.OrderBy(d => d.DoctorName);

    public async Task<IReadOnlyList<Patient>> GetPatientsAsync(Guid doctorId, CancellationToken cancellationToken = default)
    {
        await using var context = await CreateContextAsync(cancellationToken);
        return await context.PatientDoctors
            .AsNoTracking()
            .Where(a => a.DoctorId == doctorId)
            .Select(a => a.Patient!)
            .OrderBy(p => p.PatientName)
            .ToListAsync(cancellationToken);
    }
}
