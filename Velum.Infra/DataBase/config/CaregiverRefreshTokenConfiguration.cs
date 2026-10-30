using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Velum.Domain.Entities;

namespace Velum.Infra.DataBase.config;

public class CaregiverRefreshTokenConfiguration : IEntityTypeConfiguration<CaregiverRefreshTokenEntity>
{
    public void Configure(EntityTypeBuilder<CaregiverRefreshTokenEntity> builder)
    {
        builder.HasKey(t => t.Id);
        
        builder.HasOne(t => t.Caregiver)
            .WithMany()
            .HasForeignKey(t => t.CaregiverId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(t => new
        {
            t.CaregiverId,
            t.ExpiresAtUtc
        });
    }
}