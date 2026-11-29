namespace HealthWay.Agents.Domain;

/// <summary>A patient and the root of their health data and complaints.</summary>
public sealed class Patient
{
    public const int PatientIdLength = 9;

    /// <summary>The health insurance (TAJ) number, <see cref="PatientIdLength"/> characters long.</summary>
    public required string PatientId { get; init; }

    public required string FullName { get; set; }

    public required string BirthName { get; set; }

    public string? Description { get; set; }

    public ICollection<HealthData> HealthData { get; } = [];

    public ICollection<Complaint> Complaints { get; } = [];
}
