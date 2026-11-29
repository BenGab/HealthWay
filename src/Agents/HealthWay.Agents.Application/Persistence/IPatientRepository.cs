using HealthWay.Agents.Domain;

namespace HealthWay.Agents.Application.Persistence;

/// <summary>Patients, identified by their health insurance number.</summary>
public interface IPatientRepository : IRepository<Patient, string>
{
    /// <summary>Gets all patients ordered by full name, without paging.</summary>
    Task<IReadOnlyList<Patient>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>Gets the patients exactly matching every given criterion, ordered by full name.</summary>
    /// <exception cref="ArgumentException">No criterion is given.</exception>
    Task<IReadOnlyList<Patient>> SearchAsync(
        PatientSearchCriteria criteria,
        CancellationToken cancellationToken = default);
}
