using Microsoft.EntityFrameworkCore;
using Velum.Domain.Entities;

namespace Velum.Infra.DataBase;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}
    
    public DbSet<ConsumerEntity> Consumers { get; set; }
    public DbSet<ConsumerRefreshTokenEntity> ConsumersRefreshTokens { get; set; }
    public DbSet<CaregiverEntity> Caregivers { get; set; }
    public DbSet<MedicationEntity> Medications { get; set; }
    public DbSet<CommitmentEntity> Commitments { get; set; }
    public DbSet<CaregiverRefreshTokenEntity> CaregiversRefreshTokens { get; set; }
    public DbSet<PatientEntity> Patients { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
