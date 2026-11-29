using HealthWay.Agents.Application.Persistence;
using HealthWay.Agents.Domain;
using Microsoft.EntityFrameworkCore;

namespace HealthWay.Agents.Infrastructure.Persistence.Repositories;

internal sealed class HealthDataRepository(PatientDbContext context)
    : Repository<HealthData, Guid>(context), IHealthDataRepository
{
    public Task<HealthData?> GetLatestAsync(string patientId, CancellationToken cancellationToken = default) =>
        Context.HealthData
            .AsNoTracking()
            .Where(h => h.PatientId == patientId)
            .OrderByDescending(h => h.MeasuredAt)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<HealthData>> ListByPatientAsync(
        string patientId,
        DateTimeOffset from,
        DateTimeOffset to,
        CancellationToken cancellationToken = default)
    {
        // Npgsql only accepts UTC offsets for timestamptz parameters.
        var fromUtc = from.ToUniversalTime();
        var toUtc = to.ToUniversalTime();

        return await Context.HealthData
            .AsNoTracking()
            .Where(h => h.PatientId == patientId && h.MeasuredAt >= fromUtc && h.MeasuredAt < toUtc)
            .OrderByDescending(h => h.MeasuredAt)
            .ToListAsync(cancellationToken);
    }
}
