namespace HealthWay.Agents.Application.Patients.Commands;

/// <summary>Registers a new patient with the first complaint and the measurement taken with it.</summary>
/// <param name="MeasuredAt">Time of the measurement; now if <c>null</c>.</param>
public sealed record RegisterPatientWithComplaintCommand(
    string PatientId,
    string FullName,
    string BirthName,
    string Complaint,
    string Severity,
    int SystolicMmHg,
    int DiastolicMmHg,
    int HeartRateBpm,
    decimal BloodGlucoseMmolPerL,
    string? Description = null,
    DateTimeOffset? MeasuredAt = null);

/// <summary>The outcome of the command. <c>Errors</c> is set if the data was rejected.</summary>
public sealed record RegisterPatientResponse(
    string Message,
    PatientRegistrationResult? Patient = null,
    IReadOnlyList<string>? Errors = null);

/// <summary>The stored patient. <c>ComplaintId</c> is <c>null</c> if nothing was written.</summary>
public sealed record PatientRegistrationResult(
    bool AlreadyExists,
    string PatientId,
    string FullName,
    string BirthName,
    string? Description,
    Guid? ComplaintId);
