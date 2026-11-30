using HealthWay.Agents.Domain;

namespace HealthWay.Agents.Application.Patients;

/// <summary>A new patient with the first complaint and the measurement taken with it.</summary>
public sealed record PatientRegistration(
    string PatientId,
    string FullName,
    string BirthName,
    string Complaint,
    string Severity,
    DateTimeOffset MeasuredAt,
    BloodPressure BloodPressure,
    int HeartRateBpm,
    decimal BloodGlucoseMmolPerL,
    string? Description = null);

/// <summary>The stored patient. <c>ComplaintId</c> is <c>null</c> if nothing was written.</summary>
public sealed record PatientRegistrationResult(
    bool AlreadyExists,
    string PatientId,
    string FullName,
    string BirthName,
    string? Description,
    Guid? ComplaintId);
