using HealthWay.Agents.Application.Persistence;
using HealthWay.Agents.Domain;
using Microsoft.EntityFrameworkCore;

namespace HealthWay.Agents.Infrastructure.Persistence.Repositories;

internal sealed class PatientRepository(PatientDbContext context)
    : Repository<Patient, string>(context), IPatientRepository
{
    public async Task<IReadOnlyList<Patient>> ListAsync(CancellationToken cancellationToken = default) =>
        await Context.Patients
            .AsNoTracking()
            .OrderBy(p => p.FullName)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Patient>> SearchAsync(
        PatientSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var patientId = criteria.PatientId;
        var fullName = criteria.FullName?.Trim();
        var birthName = criteria.BirthName?.Trim();

        if (string.IsNullOrWhiteSpace(patientId)
            && string.IsNullOrEmpty(fullName)
            && string.IsNullOrEmpty(birthName))
        {
            throw new ArgumentException("At least one search criterion is required.", nameof(criteria));
        }

        var query = Context.Patients.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(patientId))
        {
            query = query.Where(p => p.PatientId == patientId);
        }

        if (!string.IsNullOrEmpty(fullName))
        {
            query = query.Where(p => p.FullName == fullName);
        }

        if (!string.IsNullOrEmpty(birthName))
        {
            query = query.Where(p => p.BirthName == birthName);
        }

        return await query.OrderBy(p => p.FullName).ToListAsync(cancellationToken);
    }
}
