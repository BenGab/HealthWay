using System.ComponentModel;
using FluentValidation;
using HealthWay.Agents.Application.Persistence;
using HealthWay.Agents.Domain;
using Microsoft.Extensions.Logging;

namespace HealthWay.Agents.Application.Patients;

/// <summary>The patient functions offered to the agent.</summary>
public sealed class PatientTools(
    IUnitOfWorkFactory unitOfWorkFactory,
    PatientService patientService,
    IComplaintVectorRepository vectorRepository,
    TimeProvider timeProvider,
    ILogger<PatientTools> logger)
{
    private const int MemoryLimit = 100;

    [Description("Finds patients by name or uuid. Returns an empty list if there is no such patient.")]
    public async Task<IReadOnlyList<PatientSummary>> FindPatientAsync(
        [Description("Name of the patient, or the uuid (9 digit health insurance number).")] string nameOrUuid,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("FindPatient called");

        var value = nameOrUuid.Trim();
        if (value.Length == 0)
        {
            return [];
        }

        var criteria = value.All(char.IsAsciiDigit)
            ? new PatientSearchCriteria(PatientId: value)
            : new PatientSearchCriteria(Name: value);

        await using var unitOfWork = unitOfWorkFactory.Create();
        var patients = await unitOfWork.Patients.SearchAsync(criteria, cancellationToken);

        return [.. patients.Select(p => new PatientSummary(p.FullName, p.PatientId))];
    }

    [Description(
        "Registers a new patient with a complaint and the vital signs measured now. " +
        "If the patient already exists, nothing is saved and the stored patient data is returned.")]
    public async Task<RegisterPatientResponse> RegisterPatientWithComplaintAsync(
        [Description("The uuid of the patient: the 9 digit health insurance number.")] string patientUuid,
        [Description("Full name of the patient.")] string fullName,
        [Description("Birth name of the patient.")] string birthName,
        [Description("The complaint (symptoms), in English.")] string complaint,
        [Description("Severity of the complaint: low, moderate, high or critical.")] string severity,
        [Description("Systolic (upper) blood pressure in mmHg.")] int systolicMmHg,
        [Description("Diastolic (lower) blood pressure in mmHg.")] int diastolicMmHg,
        [Description("Heart rate in beats per minute.")] int heartRateBpm,
        [Description("Blood glucose concentration in mmol/L.")] decimal bloodGlucoseMmolPerL,
        [Description("Optional note about the patient.")] string? description = null,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("RegisterPatientWithComplaint called");

        var registration = new PatientRegistration(
            patientUuid.Trim(),
            fullName,
            birthName,
            complaint,
            severity,
            timeProvider.GetUtcNow(),
            new BloodPressure(systolicMmHg, diastolicMmHg),
            heartRateBpm,
            bloodGlucoseMmolPerL,
            description);

        try
        {
            var result = await patientService.RegisterAsync(registration, cancellationToken);
            var message = result.AlreadyExists
                ? "The patient already exists, nothing was saved."
                : "The patient and the complaint were registered.";

            return new RegisterPatientResponse(message, result);
        }
        catch (ValidationException exception)
        {
            // Returned to the model, so that it can ask for the correct values.
            return new RegisterPatientResponse(
                "Nothing was saved, the data is invalid.",
                Errors: [.. exception.Errors.Select(e => e.ErrorMessage)]);
        }
    }

    [Description(
        "Searches the recorded complaints and vital signs of one patient, oldest first. " +
        "Use it to answer questions about the history of a patient or to compare measurements.")]
    public async Task<IReadOnlyList<PatientMemoryRecord>> SearchPatientInMemoryAsync(
        [Description("The uuid of the patient, as returned by FindPatient.")] string patientUuid,
        [Description("Optional symptoms to search for, in English. Leave empty to get all records.")] string? query = null,
        [Description("Optional number of days to look back, for example 365 for the last year.")] int? lastDays = null,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("SearchPatientInMemory called");

        // A blank id would remove the patient filter and return the records of everyone.
        ArgumentException.ThrowIfNullOrWhiteSpace(patientUuid);

        var criteria = new ComplaintSearchCriteria(
            query,
            PatientId: patientUuid.Trim(),
            Limit: MemoryLimit,
            RecordedFrom: lastDays is > 0 and var days ? timeProvider.GetUtcNow().AddDays(-days) : null);

        var matches = await vectorRepository.SearchAsync(criteria, cancellationToken);

        return
        [
            .. matches
                .Select(m => m.Complaint)
                .OrderBy(c => c.RecordedAt)
                .Select(c => new PatientMemoryRecord(
                    c.RecordedAt,
                    c.Text,
                    c.Severity,
                    c.BloodPressure,
                    c.HeartRateBpm,
                    c.BloodGlucoseMmolPerL))
        ];
    }
}
