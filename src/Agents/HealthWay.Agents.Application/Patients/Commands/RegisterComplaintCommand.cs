namespace HealthWay.Agents.Application.Patients.Commands;

/// <summary>Records a complaint of a registered patient with the measurement taken with it.</summary>
/// <param name="MeasuredAt">Time of the measurement; now if <c>null</c>.</param>
public sealed record RegisterComplaintCommand(
    string PatientId,
    string Complaint,
    string Severity,
    int SystolicMmHg,
    int DiastolicMmHg,
    int HeartRateBpm,
    decimal BloodGlucoseMmolPerL,
    DateTimeOffset? MeasuredAt = null);

/// <summary>
/// The outcome of the command. If the data was rejected, <c>ComplaintId</c> is <c>null</c> and <c>Errors</c> is set.
/// </summary>
public sealed record RegisterComplaintResponse(
    string Message,
    Guid? ComplaintId = null,
    IReadOnlyList<string>? Errors = null);
