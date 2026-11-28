namespace HealthWay.Agents.Domain;

/// <summary>A doctor who treats patients.</summary>
public sealed class Doctor
{
    public Guid DoctorId { get; init; } = Guid.CreateVersion7();

    public required string DoctorName { get; set; }

    public ICollection<PatientDoctor> PatientAssignments { get; } = [];
}
