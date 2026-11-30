using FluentValidation;
using HealthWay.Agents.Application.Patients.Events;
using HealthWay.Agents.Application.Persistence;
using HealthWay.Agents.Domain;
using Microsoft.Extensions.Logging;

namespace HealthWay.Agents.Application.Patients.Commands;

public sealed class RegisterPatientWithComplaintHandler(
    IUnitOfWorkFactory unitOfWorkFactory,
    IValidator<RegisterPatientWithComplaintCommand> validator,
    TimeProvider timeProvider,
    ILogger<RegisterPatientWithComplaintHandler> logger)
{
    /// <summary>
    /// Stores the patient, the measurement and the complaint in one transaction. The complaint is indexed
    /// for search afterwards, through the outbox. Nothing is written if the data is invalid or the insurance
    /// number is already registered; the stored patient is returned only if one of the names matches.
    /// </summary>
    /// <remarks>A concurrent registration of the same number fails on commit with a database error.</remarks>
    public async Task<RegisterPatientResponse> HandleAsync(
        RegisterPatientWithComplaintCommand command,
        CancellationToken cancellationToken)
    {
        command = Normalize(command);

        var validation = await validator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
        {
            return Rejected([.. validation.Errors.Select(e => e.ErrorMessage)]);
        }

        await using var unitOfWork = unitOfWorkFactory.Create();

        if (await unitOfWork.Patients.GetByIdAsync(command.PatientId, cancellationToken) is { } existing)
        {
            // Probably a mistyped insurance number: the stored data of somebody else must not be returned.
            if (!SameName(existing.FullName, command.FullName) && !SameName(existing.BirthName, command.BirthName))
            {
                return Rejected(
                    ["The health insurance number belongs to a patient with different names. Check the entry."]);
            }

            return new RegisterPatientResponse(
                "The patient already exists, nothing was saved.",
                ToResult(existing, complaintId: null));
        }

        var patient = new Patient
        {
            PatientId = command.PatientId,
            FullName = command.FullName,
            BirthName = command.BirthName,
            Description = command.Description
        };
        var healthData = new HealthData
        {
            PatientId = patient.PatientId,
            MeasuredAt = command.MeasuredAt.GetValueOrDefault(),
            BloodPressure = new BloodPressure(command.SystolicMmHg, command.DiastolicMmHg),
            HeartRateBpm = command.HeartRateBpm,
            BloodGlucoseMmolPerL = command.BloodGlucoseMmolPerL
        };
        var complaint = new Complaint
        {
            PatientId = patient.PatientId,
            HealthDataId = healthData.HealthDataId,
            Text = command.Complaint,
            RecordedAt = timeProvider.GetUtcNow()
        };

        unitOfWork.Patients.Add(patient);
        unitOfWork.HealthData.Add(healthData);
        unitOfWork.Complaints.Add(complaint);
        await unitOfWork.PublishAsync(new ComplaintRecorded(complaint.ComplaintId, command.Severity));
        await unitOfWork.CommitAsync(cancellationToken);

        logger.LogInformation("Registered a new patient with complaint {ComplaintId}", complaint.ComplaintId);

        return new RegisterPatientResponse(
            "The patient and the complaint were registered.",
            ToResult(patient, complaint.ComplaintId));
    }

    private static RegisterPatientResponse Rejected(IReadOnlyList<string> errors) =>
        new("Nothing was saved, the data is invalid.", Errors: errors);

    private static bool SameName(string stored, string entered) =>
        string.Equals(stored, entered, StringComparison.OrdinalIgnoreCase);

    private static PatientRegistrationResult ToResult(Patient patient, Guid? complaintId) =>
        new(
            AlreadyExists: complaintId is null,
            patient.PatientId,
            patient.FullName,
            patient.BirthName,
            patient.Description,
            complaintId);

    private RegisterPatientWithComplaintCommand Normalize(RegisterPatientWithComplaintCommand command) =>
        command with
        {
            PatientId = command.PatientId?.Trim() ?? string.Empty,
            FullName = command.FullName?.Trim() ?? string.Empty,
            BirthName = command.BirthName?.Trim() ?? string.Empty,
            Complaint = command.Complaint?.Trim() ?? string.Empty,
            Severity = command.Severity?.Trim() ?? string.Empty,
            // PostgreSQL timestamptz values must be written with a zero offset.
            MeasuredAt = (command.MeasuredAt ?? timeProvider.GetUtcNow()).ToUniversalTime()
        };
}
