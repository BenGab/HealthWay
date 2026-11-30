using FluentValidation;
using FluentValidation.Results;
using HealthWay.Agents.Application.Persistence;
using HealthWay.Agents.Domain;
using Microsoft.Extensions.Logging;

namespace HealthWay.Agents.Application.Patients;

public sealed class PatientService(
    IUnitOfWorkFactory unitOfWorkFactory,
    IValidator<PatientRegistration> validator,
    TimeProvider timeProvider,
    ILogger<PatientService> logger)
{
    /// <summary>
    /// Stores the patient, the measurement and the complaint in one transaction. The complaint is indexed
    /// for search afterwards, through the outbox. If the insurance number is already registered, nothing is
    /// written and the stored patient is returned.
    /// </summary>
    /// <exception cref="ValidationException">
    /// The registration is invalid, or the insurance number is registered and both names differ.
    /// </exception>
    /// <remarks>A concurrent registration of the same number fails on commit with a database error.</remarks>
    public async Task<PatientRegistrationResult> RegisterAsync(
        PatientRegistration registration,
        CancellationToken cancellationToken = default)
    {
        registration = Normalize(registration);
        await validator.ValidateAndThrowAsync(registration, cancellationToken);

        await using var unitOfWork = unitOfWorkFactory.Create();

        if (await unitOfWork.Patients.GetByIdAsync(registration.PatientId, cancellationToken) is { } existing)
        {
            // Probably a mistyped insurance number: the stored data of somebody else must not be returned.
            if (!SameName(existing.FullName, registration.FullName)
                && !SameName(existing.BirthName, registration.BirthName))
            {
                throw new ValidationException(
                [
                    new ValidationFailure(
                        nameof(PatientRegistration.PatientId),
                        "The health insurance number belongs to a patient with different names. Check the entry.")
                ]);
            }

            return ToResult(existing, complaintId: null);
        }

        var patient = new Patient
        {
            PatientId = registration.PatientId,
            FullName = registration.FullName,
            BirthName = registration.BirthName,
            Description = registration.Description
        };
        var healthData = new HealthData
        {
            PatientId = patient.PatientId,
            MeasuredAt = registration.MeasuredAt,
            BloodPressure = registration.BloodPressure,
            HeartRateBpm = registration.HeartRateBpm,
            BloodGlucoseMmolPerL = registration.BloodGlucoseMmolPerL
        };
        var complaint = new Complaint
        {
            PatientId = patient.PatientId,
            HealthDataId = healthData.HealthDataId,
            Text = registration.Complaint,
            RecordedAt = timeProvider.GetUtcNow()
        };

        unitOfWork.Patients.Add(patient);
        unitOfWork.HealthData.Add(healthData);
        unitOfWork.Complaints.Add(complaint);
        await unitOfWork.PublishAsync(new ComplaintRecorded(complaint.ComplaintId, registration.Severity));
        await unitOfWork.CommitAsync(cancellationToken);

        logger.LogInformation("Registered a new patient with complaint {ComplaintId}", complaint.ComplaintId);

        return ToResult(patient, complaint.ComplaintId);
    }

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

    private static PatientRegistration Normalize(PatientRegistration registration) =>
        registration with
        {
            FullName = registration.FullName?.Trim() ?? string.Empty,
            BirthName = registration.BirthName?.Trim() ?? string.Empty,
            Complaint = registration.Complaint?.Trim() ?? string.Empty,
            Severity = registration.Severity?.Trim() ?? string.Empty,
            // PostgreSQL timestamptz values must be written with a zero offset.
            MeasuredAt = registration.MeasuredAt.ToUniversalTime()
        };
}
