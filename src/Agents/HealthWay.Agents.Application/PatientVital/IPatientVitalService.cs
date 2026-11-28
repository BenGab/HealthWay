using System.ComponentModel;
using HealthWay.Agents.Domain;

namespace HealthWay.Agents.Application.PatientVital;

public interface IPatientVitalService
{
    [Description("Gets the latest recorded vital signs (blood pressure, heart rate, blood glucose) of a patient.")]
    Task<PatientVitals> GetLastVitalsAsync(
        [Description("Unique identifier of the patient, for example \"0199a1b2-7c3d-7e4f-8a5b-6c7d8e9f0a1b\".")] Guid patientId,
        CancellationToken cancellationToken = default);
}
