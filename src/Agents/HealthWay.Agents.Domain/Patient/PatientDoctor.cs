namespace HealthWay.Agents.Domain;

/// <summary>Assignment of a doctor to a patient.</summary>
public sealed class PatientDoctor
{
    public Guid PatientId { get; init; }

    public Guid DoctorId { get; init; }

    public DateTimeOffset AssignedAt { get; init; }

    public Patient? Patient { get; init; }

    public Doctor? Doctor { get; init; }
}
