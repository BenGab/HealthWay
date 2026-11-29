using HealthWay.Agents.Domain;

namespace HealthWay.Agents.Application.Patients;

/// <summary>A new patient with the first complaint and the measurement taken with it.</summary>
public sealed record PatientRegistration(
    string PatientId,
    string FullName,
    string BirthName,
    string Complaint,
    DateTimeOffset MeasuredAt,
    BloodPressure BloodPressure,
    int HeartRateBpm,
    decimal BloodGlucoseMmolPerL,
    string? Description = null);

public sealed record PatientRegistrationResult(string PatientId, Guid HealthDataId, Guid ComplaintId);
