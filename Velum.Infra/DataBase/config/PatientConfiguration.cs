
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Velum.Domain.Entities;

namespace Velum.Infra.DataBase.config;

public class PatientConfiguration : IEntityTypeConfiguration<PatientEntity>
{
    public void Configure(EntityTypeBuilder<PatientEntity> builder)
    {
        builder.ToTable("Patients");
        
        builder.HasKey(p => p.Id);
        
        builder.HasOne(p => p.Consumer)
            .WithMany(c => c.Patients)
            .HasForeignKey(p => p.ConsumerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Caregivers)
            .WithMany(c => c.Patients)
            .UsingEntity<Dictionary<string, object>>(
                "PatientCaregiver",
                j => j
                    .HasOne<CaregiverEntity>()
                    .WithMany()
                    .HasForeignKey("CaregiverId")
                    .OnDelete(DeleteBehavior.Cascade),
                j => j
                    .HasOne<PatientEntity>()
                    .WithMany()
                    .HasForeignKey("PatientId")
                    .OnDelete(DeleteBehavior.Cascade),
                j =>
                {
                    j.HasKey("PatientId", "CaregiverId");
                }
            );
    }
}