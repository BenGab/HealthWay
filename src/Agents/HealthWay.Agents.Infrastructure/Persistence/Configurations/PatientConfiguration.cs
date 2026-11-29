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
        builder.Property(x => x.PatientId)
            .HasColumnName("patient_id")
            .HasMaxLength(Patient.PatientIdLength)
            .ValueGeneratedNever();

        builder.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(200);
        builder.Property(x => x.BirthName).HasColumnName("birth_name").HasMaxLength(200);
        builder.Property(x => x.Description).HasColumnName("description");

        builder.HasIndex(x => x.FullName);
        builder.HasIndex(x => x.BirthName);
    }
}
