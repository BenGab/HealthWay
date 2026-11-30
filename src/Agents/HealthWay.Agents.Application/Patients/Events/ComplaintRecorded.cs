using HealthWay.Agents.Domain;

namespace HealthWay.Agents.Application.Patients.Events;

/// <summary>A complaint and its measurement were committed to the system of record.</summary>
public sealed record ComplaintRecorded(Complaint Complaint, HealthData HealthData);
