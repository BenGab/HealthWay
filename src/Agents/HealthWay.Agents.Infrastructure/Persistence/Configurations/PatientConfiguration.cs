using HealthWay.Agents.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthWay.Agents.Infrastructure.Persistence.Configurations;

internal sealed class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("patient");

        builder.HasKey(x => x.PatientId);
        builder.Property(x => x.PatientId).HasColumnName("patient_id").ValueGeneratedNever();

        builder.Property(x => x.PatientName).HasColumnName("patient_name").HasMaxLength(200);
        builder.Property(x => x.Description).HasColumnName("description");
    }
}
