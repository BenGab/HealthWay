using System.ComponentModel;
using HealthWay.Agents.Application.Patients.Commands;
using HealthWay.Agents.Application.Patients.Queries;
using Wolverine;

namespace HealthWay.Agents.Application.Patients;

/// <summary>
/// The patient functions offered to the agent. Each one only sends a command or query; its handler holds the logic.
/// </summary>
public sealed class PatientTools(IMessageBus bus)
{
    [Description("Finds patients by name or uuid. Returns an empty list if there is no such patient.")]
    public async Task<IReadOnlyList<PatientSummary>> FindPatientAsync(
        [Description("Name of the patient, or the uuid (9 digit health insurance number).")] string nameOrUuid,
        CancellationToken cancellationToken = default)
    {
        var result = await bus.InvokeAsync<FindPatientResult>(new FindPatientQuery(nameOrUuid), cancellationToken);

        return result.Patients;
    }

    [Description(
        "Registers a new patient, without a complaint. " +
        "If the patient already exists, nothing is saved and the stored patient data is returned.")]
    public Task<RegisterPatientResponse> RegisterPatientAsync(
        [Description("The uuid of the patient: the 9 digit health insurance number.")] string patientUuid,
        [Description("Full name of the patient.")] string fullName,
        [Description("Birth name of the patient.")] string birthName,
        [Description("Optional note about the patient.")] string? description = null,
        CancellationToken cancellationToken = default) =>
        bus.InvokeAsync<RegisterPatientResponse>(
            new RegisterPatientCommand(patientUuid, fullName, birthName, description),
            cancellationToken);

    [Description("Records a complaint of a registered patient, with the vital signs measured now.")]
    public Task<RegisterComplaintResponse> RegisterComplaintAsync(
        [Description("The uuid of the patient, as returned by FindPatient.")] string patientUuid,
        [Description("The complaint (symptoms), in English.")] string complaint,
        [Description("Severity of the complaint: low, moderate, high or critical.")] string severity,
        [Description("Systolic (upper) blood pressure in mmHg.")] int systolicMmHg,
        [Description("Diastolic (lower) blood pressure in mmHg.")] int diastolicMmHg,
        [Description("Heart rate in beats per minute.")] int heartRateBpm,
        [Description("Blood glucose concentration in mmol/L.")] decimal bloodGlucoseMmolPerL,
        CancellationToken cancellationToken = default) =>
        bus.InvokeAsync<RegisterComplaintResponse>(
            new RegisterComplaintCommand(
                patientUuid,
                complaint,
                severity,
                systolicMmHg,
                diastolicMmHg,
                heartRateBpm,
                bloodGlucoseMmolPerL),
            cancellationToken);

    [Description(
        "Searches the recorded complaints and vital signs of one patient, oldest first. " +
        "Use it to answer questions about the history of a patient or to compare measurements.")]
    public async Task<IReadOnlyList<PatientMemoryRecord>> SearchPatientInMemoryAsync(
        [Description("The uuid of the patient, as returned by FindPatient.")] string patientUuid,
        [Description("Optional symptoms to search for, in English. Leave empty to get all records.")] string? query = null,
        [Description("Optional number of days to look back, for example 365 for the last year.")] int? lastDays = null,
        CancellationToken cancellationToken = default)
    {
        var result = await bus.InvokeAsync<SearchPatientInMemoryResult>(
            new SearchPatientInMemoryQuery(patientUuid, query, lastDays),
            cancellationToken);

        return result.Records;
    }

}
