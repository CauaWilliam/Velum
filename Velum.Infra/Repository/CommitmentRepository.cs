using Microsoft.EntityFrameworkCore;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;
using Velum.Infra.DataBase;

namespace Velum.Infra.Repository;

public class CommitmentRepository(AppDbContext dbContext) : ICommitmentRepository
{
    public async Task<CommitmentEntity> CreateAsync(CommitmentEntity commitment)
    {
        var result = await dbContext.Commitments.AddAsync(commitment);
        await dbContext.SaveChangesAsync();
        return result.Entity;
    }

    public async Task<CommitmentEntity?> FindByIdAsync(Guid id)
    {
        return await dbContext.Commitments.FindAsync(id);
    }

    public async Task<IReadOnlyList<CommitmentEntity>> GetByPatientIdAsync(Guid patientId)
    {
        return await dbContext.Commitments
            .AsNoTracking()
            .Where(c => c.PatientId == patientId)
            .OrderBy(c => c.Time)
            .ToListAsync();
    }

    public async Task DeleteAsync(CommitmentEntity commitment)
    {
        dbContext.Commitments.Remove(commitment);
        await dbContext.SaveChangesAsync();
    }
}
