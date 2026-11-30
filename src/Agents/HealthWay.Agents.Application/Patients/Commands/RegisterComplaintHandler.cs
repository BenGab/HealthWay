using FluentValidation;
using HealthWay.Agents.Application.Patients.Events;
using HealthWay.Agents.Application.Persistence;
using HealthWay.Agents.Domain;
using Microsoft.Extensions.Logging;

namespace HealthWay.Agents.Application.Patients.Commands;

public sealed class RegisterComplaintHandler(
    IUnitOfWorkFactory unitOfWorkFactory,
    IValidator<RegisterComplaintCommand> validator,
    TimeProvider timeProvider,
    ILogger<RegisterComplaintHandler> logger)
{
    /// <summary>
    /// Stores the measurement and the complaint in one transaction. The complaint is indexed for search
    /// afterwards, through the outbox. Nothing is written if the data is invalid or the patient is not registered.
    /// </summary>
    public async Task<RegisterComplaintResponse> HandleAsync(
        RegisterComplaintCommand command,
        CancellationToken cancellationToken)
    {
        command = Normalize(command);

        var validation = await validator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
        {
            return Rejected([.. validation.Errors.Select(e => e.ErrorMessage)]);
        }

        await using var unitOfWork = unitOfWorkFactory.Create();

        if (await unitOfWork.Patients.GetByIdAsync(command.PatientId, cancellationToken) is null)
        {
            return Rejected(["There is no patient with this health insurance number. Register the patient first."]);
        }

        var healthData = new HealthData
        {
            PatientId = command.PatientId,
            MeasuredAt = command.MeasuredAt.GetValueOrDefault(),
            BloodPressure = new BloodPressure(command.SystolicMmHg, command.DiastolicMmHg),
            HeartRateBpm = command.HeartRateBpm,
            BloodGlucoseMmolPerL = command.BloodGlucoseMmolPerL
        };
        var complaint = new Complaint
        {
            PatientId = command.PatientId,
            HealthDataId = healthData.HealthDataId,
            Text = command.Complaint,
            Severity = command.Severity,
            RecordedAt = timeProvider.GetUtcNow()
        };

        unitOfWork.HealthData.Add(healthData);
        unitOfWork.Complaints.Add(complaint);
        await unitOfWork.PublishAsync(new ComplaintRecorded(complaint, healthData));
        await unitOfWork.CommitAsync(cancellationToken);

        logger.LogInformation("Registered complaint {ComplaintId}", complaint.ComplaintId);

        return new RegisterComplaintResponse("The complaint was registered.", complaint.ComplaintId);
    }

    private static RegisterComplaintResponse Rejected(IReadOnlyList<string> errors) =>
        new("Nothing was saved, the data is invalid.", Errors: errors);

    private RegisterComplaintCommand Normalize(RegisterComplaintCommand command) =>
        command with
        {
            PatientId = command.PatientId?.Trim() ?? string.Empty,
            Complaint = command.Complaint?.Trim() ?? string.Empty,
            Severity = command.Severity?.Trim() ?? string.Empty,
            // PostgreSQL timestamptz values must be written with a zero offset.
            MeasuredAt = (command.MeasuredAt ?? timeProvider.GetUtcNow()).ToUniversalTime()
        };
}
