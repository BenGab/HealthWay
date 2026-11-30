using HealthWay.Agents.Application.Persistence;

namespace HealthWay.Agents.Application.Patients.Events;

/// <summary>Copies a committed complaint into the search index. Safe to run more than once.</summary>
public sealed class ComplaintRecordedHandler(IComplaintVectorRepository vectorRepository)
{
    public Task HandleAsync(ComplaintRecorded message, CancellationToken cancellationToken)
    {
        var (complaint, healthData) = message;

        return vectorRepository.UpsertAsync(
            new ComplaintDocument(
                complaint.ComplaintId,
                complaint.PatientId,
                complaint.HealthDataId,
                complaint.Text,
                complaint.Severity,
                complaint.RecordedAt,
                healthData.BloodPressure,
                healthData.HeartRateBpm,
                healthData.BloodGlucoseMmolPerL),
            cancellationToken);
    }
}
