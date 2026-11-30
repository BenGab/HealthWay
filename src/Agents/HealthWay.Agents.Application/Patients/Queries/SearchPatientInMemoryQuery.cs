using System.ComponentModel;
using HealthWay.Agents.Domain;

namespace HealthWay.Agents.Application.Patients.Queries;

/// <summary>Searches the indexed complaints of one patient.</summary>
/// <param name="PatientUuid">Health insurance number; required.</param>
/// <param name="Query">English free text describing symptoms; all records if blank.</param>
/// <param name="LastDays">Number of days to look back; no limit if <c>null</c> or not positive.</param>
public sealed record SearchPatientInMemoryQuery(string PatientUuid, string? Query = null, int? LastDays = null);

public sealed record SearchPatientInMemoryResult(IReadOnlyList<PatientMemoryRecord> Records);

public sealed record PatientMemoryRecord(
    [property: Description("Date and time of the record (UTC, ISO 8601).")] DateTimeOffset RecordedAt,
    string ClinicalText,
    string Severity,
    BloodPressure BloodPressure,
    int HeartRateBpm,
    [property: Description("Blood glucose concentration in mmol/L.")] decimal BloodGlucoseMmolPerL);
