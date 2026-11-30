using HealthWay.Agents.Domain;

namespace HealthWay.Agents.Application.Persistence;

/// <summary>A complaint with the vital signs it can be filtered by.</summary>
public sealed record ComplaintDocument(
    Guid ComplaintId,
    string PatientId,
    Guid HealthDataId,
    string Text,
    string Severity,
    DateTimeOffset RecordedAt,
    BloodPressure BloodPressure,
    int HeartRateBpm,
    decimal BloodGlucoseMmolPerL);

/// <summary>A search hit.</summary>
public sealed record ComplaintMatch(ComplaintDocument Complaint, float? Score);
