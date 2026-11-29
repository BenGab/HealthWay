using FluentValidation;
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
    /// for search afterwards, through the outbox.
    /// </summary>
    /// <exception cref="ValidationException">The registration is invalid.</exception>
    /// <exception cref="PatientAlreadyExistsException">The insurance number is already registered.</exception>
    /// <remarks>A concurrent registration of the same number fails on commit with a database error.</remarks>
    public async Task<PatientRegistrationResult> RegisterAsync(
        PatientRegistration registration,
        CancellationToken cancellationToken = default)
    {
        registration = Normalize(registration);
        await validator.ValidateAndThrowAsync(registration, cancellationToken);

        await using var unitOfWork = unitOfWorkFactory.Create();

        if (await unitOfWork.Patients.GetByIdAsync(registration.PatientId, cancellationToken) is not null)
        {
            throw new PatientAlreadyExistsException(registration.PatientId);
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
        await unitOfWork.PublishAsync(new ComplaintRecorded(complaint.ComplaintId));
        await unitOfWork.CommitAsync(cancellationToken);

        logger.LogInformation("Registered a new patient with complaint {ComplaintId}", complaint.ComplaintId);

        return new PatientRegistrationResult(patient.PatientId, healthData.HealthDataId, complaint.ComplaintId);
    }

    private static PatientRegistration Normalize(PatientRegistration registration) =>
        registration with
        {
            FullName = registration.FullName?.Trim() ?? string.Empty,
            BirthName = registration.BirthName?.Trim() ?? string.Empty,
            Complaint = registration.Complaint?.Trim() ?? string.Empty,
            // PostgreSQL timestamptz values must be written with a zero offset.
            MeasuredAt = registration.MeasuredAt.ToUniversalTime()
        };
}
