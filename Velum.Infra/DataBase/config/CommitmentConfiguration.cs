using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Velum.Domain.Entities;

namespace Velum.Infra.DataBase.config;

public class CommitmentConfiguration : IEntityTypeConfiguration<CommitmentEntity>
{
    public void Configure(EntityTypeBuilder<CommitmentEntity> builder)
    {
        builder.ToTable("Commitiments");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.HasOne(c => c.Patient)
            .WithMany(p => p.Commitments)
            .HasForeignKey(m => m.PatientId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
