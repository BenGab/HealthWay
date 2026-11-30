using System.Text.Json.Serialization;

namespace HealthWay.Agents.Domain;

/// <summary>Symptoms reported by a patient, together with the measurement taken at that time.</summary>
public sealed class Complaint
{
    public Guid ComplaintId { get; init; } = Guid.CreateVersion7();

    public required string PatientId { get; init; }

    public Guid HealthDataId { get; init; }

    public required string Text { get; init; }

    public required string Severity { get; init; }

    public DateTimeOffset RecordedAt { get; init; }

    [JsonIgnore]
    public Patient? Patient { get; init; }

    [JsonIgnore]
    public HealthData? HealthData { get; init; }
}
