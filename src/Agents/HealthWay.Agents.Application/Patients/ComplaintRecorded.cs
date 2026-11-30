namespace HealthWay.Agents.Application.Patients;

/// <summary>A complaint was committed to the system of record.</summary>
public sealed record ComplaintRecorded(Guid ComplaintId, string Severity);
