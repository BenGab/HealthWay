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
        var name = criteria.Name?.Trim();

        if (string.IsNullOrWhiteSpace(patientId) && string.IsNullOrEmpty(name))
        {
            throw new ArgumentException("At least one search criterion is required.", nameof(criteria));
        }

        var query = Context.Patients.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(patientId))
        {
            query = query.Where(p => p.PatientId == patientId);
        }

        if (!string.IsNullOrEmpty(name))
        {
            // Without wildcards ILIKE is a case-insensitive equality; the input must not add any.
            var pattern = name.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");
            query = query.Where(p =>
                EF.Functions.ILike(p.FullName, pattern, @"\") || EF.Functions.ILike(p.BirthName, pattern, @"\"));
        }

        return await query.OrderBy(p => p.FullName).ToListAsync(cancellationToken);
    }
}
