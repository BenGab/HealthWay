namespace HealthWay.Agents.Application.Persistence;

/// <summary>
/// Exact-match patient search. Blank values are ignored, the others must all match; names are trimmed.
/// </summary>
/// <param name="PatientId">Health insurance number.</param>
/// <param name="FullName">Full name, case-sensitive.</param>
/// <param name="BirthName">Birth name, case-sensitive.</param>
public sealed record PatientSearchCriteria(
    string? PatientId = null,
    string? FullName = null,
    string? BirthName = null);
