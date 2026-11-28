namespace HealthWay.Agents.Domain;

/// <summary>A patient and the root of their health data.</summary>
public sealed class Patient
{
    public Guid PatientId { get; init; } = Guid.CreateVersion7();

    public required string PatientName { get; set; }

    public string? Description { get; set; }

    public ICollection<PatientDoctor> DoctorAssignments { get; } = [];

    public ICollection<HealthData> HealthData { get; } = [];
}
