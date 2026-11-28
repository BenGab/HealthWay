using HealthWay.Agents.Domain;

namespace HealthWay.Agents.Application.Persistence;

/// <summary>Patients and their doctor assignments.</summary>
public interface IPatientRepository : IEditableRepository<Patient>
{
    /// <summary>Gets the doctors assigned to a patient, ordered by name.</summary>
    Task<IReadOnlyList<Doctor>> GetDoctorsAsync(Guid patientId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Assigns a doctor to a patient. Returns <c>false</c> if already assigned.
    /// Unknown ids and concurrent duplicate assignments fail with a database error.
    /// </summary>
    Task<bool> AssignDoctorAsync(Guid patientId, Guid doctorId, CancellationToken cancellationToken = default);

    /// <summary>Removes an assignment. Returns <c>false</c> if there was none.</summary>
    Task<bool> UnassignDoctorAsync(Guid patientId, Guid doctorId, CancellationToken cancellationToken = default);
}
