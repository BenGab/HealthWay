using System.ComponentModel;
using HealthWay.Agents.Domain;

namespace HealthWay.Agents.Application.PatientVital;

public interface IPatientVitalService
{
    [Description("Gets the latest recorded vital signs (blood pressure, heart rate, blood glucose) of a patient.")]
    Task<PatientVitals> GetLastVitalsAsync(
        [Description("Health insurance number of the patient (9 characters), for example \"123456789\".")] string patientId,
        CancellationToken cancellationToken = default);
}
