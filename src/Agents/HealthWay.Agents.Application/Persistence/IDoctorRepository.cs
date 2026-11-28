using HealthWay.Agents.Domain;

namespace HealthWay.Agents.Application.Persistence;

/// <summary>Doctors.</summary>
public interface IDoctorRepository : IEditableRepository<Doctor>
{
    /// <summary>Gets the patients assigned to a doctor, ordered by name.</summary>
    Task<IReadOnlyList<Patient>> GetPatientsAsync(Guid doctorId, CancellationToken cancellationToken = default);
}
