namespace HealthWay.Agents.Application.Patients;

public sealed class PatientAlreadyExistsException(string patientId)
    : Exception($"A patient with health insurance number '{patientId}' already exists.")
{
    public string PatientId { get; } = patientId;
}
