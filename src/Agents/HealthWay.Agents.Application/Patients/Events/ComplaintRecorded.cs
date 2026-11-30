namespace HealthWay.Agents.Application.Patients.Events;

/// <summary>A complaint was committed to the system of record.</summary>
public sealed record ComplaintRecorded(Guid ComplaintId, string Severity);
