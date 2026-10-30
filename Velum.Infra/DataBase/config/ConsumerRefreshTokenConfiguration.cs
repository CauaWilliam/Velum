using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Velum.Domain.Entities;

namespace Velum.Infra.DataBase.config;

public sealed class ConsumerRefreshTokenConfiguration: IEntityTypeConfiguration<ConsumerRefreshTokenEntity>
{
    public void Configure(
        EntityTypeBuilder<ConsumerRefreshTokenEntity> builder)
    {

        builder.HasKey(rt => rt.Id);
        
        builder.HasOne<ConsumerEntity>()
            .WithMany()
            .HasForeignKey(rt => rt.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasIndex(rt => new
        {
            rt.UserId,
            rt.ExpiresAtUtc
        });
    }
}