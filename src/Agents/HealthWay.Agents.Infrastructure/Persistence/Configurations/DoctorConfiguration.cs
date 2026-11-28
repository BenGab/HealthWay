using HealthWay.Agents.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthWay.Agents.Infrastructure.Persistence.Configurations;

internal sealed class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.ToTable("doctor");

        builder.HasKey(x => x.DoctorId);
        builder.Property(x => x.DoctorId).HasColumnName("doctor_id").ValueGeneratedNever();

        builder.Property(x => x.DoctorName).HasColumnName("doctor_name").HasMaxLength(200);
    }
}
