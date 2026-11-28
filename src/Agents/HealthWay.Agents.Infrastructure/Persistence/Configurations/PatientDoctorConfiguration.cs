using HealthWay.Agents.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthWay.Agents.Infrastructure.Persistence.Configurations;

internal sealed class PatientDoctorConfiguration : IEntityTypeConfiguration<PatientDoctor>
{
    public void Configure(EntityTypeBuilder<PatientDoctor> builder)
    {
        builder.ToTable("patient_doctor");

        builder.HasKey(x => new { x.PatientId, x.DoctorId });
        builder.Property(x => x.PatientId).HasColumnName("patient_id");
        builder.Property(x => x.DoctorId).HasColumnName("doctor_id");

        builder.Property(x => x.AssignedAt).HasColumnName("assigned_at");

        builder.HasOne(x => x.Patient)
            .WithMany(x => x.DoctorAssignments)
            .HasForeignKey(x => x.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Doctor)
            .WithMany(x => x.PatientAssignments)
            .HasForeignKey(x => x.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
