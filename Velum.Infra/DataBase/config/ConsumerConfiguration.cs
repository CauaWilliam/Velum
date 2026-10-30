using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Velum.Domain.Entities;

namespace Velum.Infra.DataBase.config;

public class ConsumerConfiguration : IEntityTypeConfiguration<ConsumerEntity>
{
    public void Configure(EntityTypeBuilder<ConsumerEntity> builder)
    {
        builder.HasKey(u => u.Id);
        
        builder.HasIndex(u => u.Email).IsUnique();
        
        builder.Property(u => u.UserRole)
            .HasColumnName("Role")
            .HasConversion<string>()
            .IsRequired();
    }
}