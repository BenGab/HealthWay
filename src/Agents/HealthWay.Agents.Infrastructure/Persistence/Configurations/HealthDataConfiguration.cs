using HealthWay.Agents.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthWay.Agents.Infrastructure.Persistence.Configurations;

internal sealed class HealthDataConfiguration : IEntityTypeConfiguration<HealthData>
{
    public void Configure(EntityTypeBuilder<HealthData> builder)
    {
        builder.ToTable("health_data");

        builder.HasKey(x => x.HealthDataId);
        builder.Property(x => x.HealthDataId).HasColumnName("health_data_id").ValueGeneratedNever();

        // Length and type follow the referenced patient key.
        builder.Property(x => x.PatientId).HasColumnName("patient_id");
        builder.Property(x => x.MeasuredAt).HasColumnName("measured_at");

        builder.ComplexProperty(x => x.BloodPressure, bloodPressure =>
        {
            bloodPressure.Property(x => x.SystolicMmHg).HasColumnName("systolic_mm_hg");
            bloodPressure.Property(x => x.DiastolicMmHg).HasColumnName("diastolic_mm_hg");
        });

        builder.Property(x => x.HeartRateBpm).HasColumnName("heart_rate_bpm");
        builder.Property(x => x.BloodGlucoseMmolPerL)
            .HasColumnName("blood_glucose_mmol_per_l")
            .HasPrecision(5, 2);

        builder.HasOne(x => x.Patient)
            .WithMany(x => x.HealthData)
            .HasForeignKey(x => x.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.PatientId, x.MeasuredAt }).IsDescending(false, true);
    }
}
