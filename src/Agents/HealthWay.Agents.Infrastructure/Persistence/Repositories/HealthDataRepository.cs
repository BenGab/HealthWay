using HealthWay.Agents.Application.Persistence;
using HealthWay.Agents.Domain;
using Microsoft.EntityFrameworkCore;

namespace HealthWay.Agents.Infrastructure.Persistence.Repositories;

internal sealed class HealthDataRepository(IDbContextFactory<PatientDbContext> contextFactory)
    : Repository<HealthData>(contextFactory), IHealthDataRepository
{
    public async Task<HealthData?> GetLatestAsync(Guid patientId, CancellationToken cancellationToken = default)
    {
        await using var context = await CreateContextAsync(cancellationToken);
        return await context.HealthData
            .AsNoTracking()
            .Where(h => h.PatientId == patientId)
            .OrderByDescending(h => h.MeasuredAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<HealthData>> ListByPatientAsync(
        Guid patientId,
        DateTimeOffset from,
        DateTimeOffset to,
        CancellationToken cancellationToken = default)
    {
        // Npgsql only accepts UTC offsets for timestamptz parameters.
        var fromUtc = from.ToUniversalTime();
        var toUtc = to.ToUniversalTime();

        await using var context = await CreateContextAsync(cancellationToken);
        return await context.HealthData
            .AsNoTracking()
            .Where(h => h.PatientId == patientId && h.MeasuredAt >= fromUtc && h.MeasuredAt < toUtc)
            .OrderByDescending(h => h.MeasuredAt)
            .ToListAsync(cancellationToken);
    }
}
