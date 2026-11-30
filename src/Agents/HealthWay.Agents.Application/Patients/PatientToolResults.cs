using System.ComponentModel;
using HealthWay.Agents.Domain;

namespace HealthWay.Agents.Application.Patients;

public sealed record PatientSummary(
    [property: Description("Full name of the patient.")] string Name,
    [property: Description("Health insurance number of the patient.")] string Uuid);

public sealed record RegisterPatientResponse(
    string Message,
    PatientRegistrationResult? Patient = null,
    IReadOnlyList<string>? Errors = null);

public sealed record PatientMemoryRecord(
    [property: Description("Date and time of the record (UTC, ISO 8601).")] DateTimeOffset RecordedAt,
    string ClinicalText,
    string Severity,
    BloodPressure BloodPressure,
    int HeartRateBpm,
    [property: Description("Blood glucose concentration in mmol/L.")] decimal BloodGlucoseMmolPerL);
