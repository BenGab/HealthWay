using System.Text.Json.Serialization;

namespace HealthWay.Agents.Domain;

/// <summary>One measurement of a patient's vital signs.</summary>
public sealed class HealthData
{
    public Guid HealthDataId { get; init; } = Guid.CreateVersion7();

    public required string PatientId { get; init; }

    public DateTimeOffset MeasuredAt { get; init; }

    public required BloodPressure BloodPressure { get; init; }

    public int HeartRateBpm { get; init; }

    public decimal BloodGlucoseMmolPerL { get; init; }

    [JsonIgnore]
    public Patient? Patient { get; init; }
}
