using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Velum.Domain.Entities;

namespace Velum.Infra.DataBase.config;

public class CaregiverConfiguration : IEntityTypeConfiguration<CaregiverEntity>
{
    public void Configure(EntityTypeBuilder<CaregiverEntity> builder)
    {
        builder.HasKey(c => c.Id);
            
        builder.HasOne(x => x.Consumer)
            .WithMany(x => x.Caregivers)
            .HasForeignKey("ConsumerId")
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Property(u => u.UserRole)
            .HasColumnName("Role")
            .HasConversion<string>()
            .IsRequired();
    }
}