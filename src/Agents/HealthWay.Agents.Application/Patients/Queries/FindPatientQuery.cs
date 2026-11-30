using System.ComponentModel;

namespace HealthWay.Agents.Application.Patients.Queries;

/// <summary>Finds patients by name, or by health insurance number if the value contains only digits.</summary>
public sealed record FindPatientQuery(string NameOrUuid);

public sealed record FindPatientResult(IReadOnlyList<PatientSummary> Patients);

public sealed record PatientSummary(
    [property: Description("Full name of the patient.")] string Name,
    [property: Description("Health insurance number of the patient.")] string Uuid);
