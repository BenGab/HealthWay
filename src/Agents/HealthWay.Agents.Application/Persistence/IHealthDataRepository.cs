using HealthWay.Agents.Domain;

namespace HealthWay.Agents.Application.Persistence;

/// <summary>The append-only series of patient measurements.</summary>
/// <remarks><see cref="HealthData.MeasuredAt"/> must have a zero (UTC) offset when adding.</remarks>
public interface IHealthDataRepository : IRepository<HealthData, Guid>
{
    /// <summary>Gets the most recent measurement of a patient, or <c>null</c> if there is none.</summary>
    Task<HealthData?> GetLatestAsync(string patientId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets measurements from <paramref name="from"/> (inclusive) to <paramref name="to"/> (exclusive), newest first.
    /// </summary>
    Task<IReadOnlyList<HealthData>> ListByPatientAsync(
        string patientId,
        DateTimeOffset from,
        DateTimeOffset to,
        CancellationToken cancellationToken = default);
}
