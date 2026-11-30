using HealthWay.Agents.Domain;

namespace HealthWay.Agents.Application.Persistence;

/// <summary>An inclusive range.</summary>
public sealed record ValueRange<T>(T Min, T Max) where T : struct;

/// <summary>Filters of a complaint search; <c>null</c> or blank filters are not applied.</summary>
/// <param name="Query">English free text describing the symptoms.</param>
/// <param name="PatientId">Health insurance number.</param>
/// <param name="RecordedFrom">Oldest recording time to include.</param>
public sealed record ComplaintSearchCriteria(
    string? Query = null,
    string? PatientId = null,
    ValueRange<int>? SystolicMmHg = null,
    ValueRange<int>? DiastolicMmHg = null,
    ValueRange<int>? HeartRateBpm = null,
    ValueRange<decimal>? BloodGlucoseMmolPerL = null,
    int Limit = 10,
    DateTimeOffset? RecordedFrom = null)
{
    private const int PressureTolerance = 10;
    private const int HeartRateTolerance = 10;
    private const decimal GlucoseTolerance = 1.0m;

    /// <summary>Complaints of any patient recorded with vital signs close to the given measurement.</summary>
    public static ComplaintSearchCriteria SimilarTo(HealthData healthData, string? query = null, int limit = 10) =>
        new(
            query,
            SystolicMmHg: Around(healthData.BloodPressure.SystolicMmHg, PressureTolerance),
            DiastolicMmHg: Around(healthData.BloodPressure.DiastolicMmHg, PressureTolerance),
            HeartRateBpm: Around(healthData.HeartRateBpm, HeartRateTolerance),
            BloodGlucoseMmolPerL: new(
                healthData.BloodGlucoseMmolPerL - GlucoseTolerance,
                healthData.BloodGlucoseMmolPerL + GlucoseTolerance),
            Limit: limit);

    private static ValueRange<int> Around(int value, int tolerance) => new(value - tolerance, value + tolerance);
}
