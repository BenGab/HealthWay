using HealthWay.Agents.Domain;

namespace HealthWay.Agents.Application.Persistence;

/// <summary>Complaints as stored in the system of record.</summary>
/// <remarks><see cref="Complaint.RecordedAt"/> must have a zero (UTC) offset when adding.</remarks>
public interface IComplaintRepository : IRepository<Complaint, Guid>
{
    /// <summary>Gets the complaints of a patient, newest first.</summary>
    Task<IReadOnlyList<Complaint>> ListByPatientAsync(string patientId, CancellationToken cancellationToken = default);
}
