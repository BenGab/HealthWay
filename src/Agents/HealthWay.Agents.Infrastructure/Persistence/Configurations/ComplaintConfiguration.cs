using HealthWay.Agents.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthWay.Agents.Infrastructure.Persistence.Configurations;

internal sealed class ComplaintConfiguration : IEntityTypeConfiguration<Complaint>
{
    public void Configure(EntityTypeBuilder<Complaint> builder)
    {
        builder.ToTable("complaint");

        builder.HasKey(x => x.ComplaintId);
        builder.Property(x => x.ComplaintId).HasColumnName("complaint_id").ValueGeneratedNever();

        builder.Property(x => x.PatientId).HasColumnName("patient_id");
        builder.Property(x => x.HealthDataId).HasColumnName("health_data_id");
        builder.Property(x => x.Text).HasColumnName("text").HasMaxLength(4000);
        builder.Property(x => x.Severity).HasColumnName("severity").HasMaxLength(20);
        builder.Property(x => x.RecordedAt).HasColumnName("recorded_at");

        builder.HasOne(x => x.Patient)
            .WithMany(x => x.Complaints)
            .HasForeignKey(x => x.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.HealthData)
            .WithMany()
            .HasForeignKey(x => x.HealthDataId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.PatientId, x.RecordedAt }).IsDescending(false, true);
    }
}
