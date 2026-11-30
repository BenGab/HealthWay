namespace HealthWay.Agents.Application.Persistence;

/// <summary>Patient search. Blank values are ignored, the others must all match; names are trimmed.</summary>
/// <param name="PatientId">Health insurance number, exact match.</param>
/// <param name="Name">Full name or birth name, case-insensitive; accents and word order must match.</param>
public sealed record PatientSearchCriteria(
    string? PatientId = null,
    string? Name = null);
