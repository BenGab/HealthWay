using HealthWay.Agents.Application.Persistence;
using Microsoft.Extensions.Logging;

namespace HealthWay.Agents.Application.Patients.Events;

/// <summary>Copies a committed complaint into the search index. Safe to run more than once.</summary>
public sealed class ComplaintRecordedHandler(
    IUnitOfWorkFactory unitOfWorkFactory,
    IComplaintVectorRepository vectorRepository,
    ILogger<ComplaintRecordedHandler> logger)
{
    public async Task HandleAsync(ComplaintRecorded message, CancellationToken cancellationToken)
    {
        await using var unitOfWork = unitOfWorkFactory.Create();

        var complaint = await unitOfWork.Complaints.GetByIdAsync(message.ComplaintId, cancellationToken);
        if (complaint is null)
        {
            logger.LogWarning("Complaint {ComplaintId} does not exist, nothing to index", message.ComplaintId);
            return;
        }

        var healthData = await unitOfWork.HealthData.GetByIdAsync(complaint.HealthDataId, cancellationToken)
            ?? throw new InvalidOperationException($"Health data {complaint.HealthDataId} does not exist.");

        await vectorRepository.UpsertAsync(
            new ComplaintDocument(
                complaint.ComplaintId,
                complaint.PatientId,
                complaint.HealthDataId,
                complaint.Text,
                message.Severity,
                complaint.RecordedAt,
                healthData.BloodPressure,
                healthData.HeartRateBpm,
                healthData.BloodGlucoseMmolPerL),
            cancellationToken);
    }
}
