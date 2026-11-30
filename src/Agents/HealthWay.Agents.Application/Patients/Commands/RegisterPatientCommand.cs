namespace HealthWay.Agents.Application.Patients.Commands;

/// <summary>Registers a new patient.</summary>
public sealed record RegisterPatientCommand(
    string PatientId,
    string FullName,
    string BirthName,
    string? Description = null);

/// <summary>The outcome of the command. <c>Errors</c> is set if the data was rejected.</summary>
public sealed record RegisterPatientResponse(
    string Message,
    PatientRegistrationResult? Patient = null,
    IReadOnlyList<string>? Errors = null);

/// <summary>The stored patient. <c>AlreadyExists</c> is <c>true</c> if nothing was written.</summary>
public sealed record PatientRegistrationResult(
    bool AlreadyExists,
    string PatientId,
    string FullName,
    string BirthName,
    string? Description);
