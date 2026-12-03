using Microsoft.EntityFrameworkCore;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;
using Velum.Infra.DataBase;

namespace Velum.Infra.Repository;

public class CaregiverRepository(AppDbContext _dbContext) : ICaregiverRepository
{
    public async Task<Guid> CreateAsync(CaregiverEntity caregiver)
    {
        var response = await _dbContext.Caregivers.AddAsync(caregiver);
        await _dbContext.SaveChangesAsync();
        return response.Entity.Id;
    }

    public async Task<CaregiverEntity> GetByIdAsync(Guid id)
    {
        var response = await _dbContext.Caregivers.FirstOrDefaultAsync(c => c.Id == id);
        return response!;
    }

    public async Task<CaregiverEntity?> FindByEmailAsync(string email)
    {
        return await _dbContext.Caregivers.FirstOrDefaultAsync(c => c.Email == email);
    }

    public async Task<CaregiverEntity?> FindByIdAsync(Guid id)
    {
        return await _dbContext.Caregivers.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IReadOnlyList<CaregiverEntity>> GetByConsumerIdAsync(Guid consumerId,  int pageNumber, int pageSize)
    {
        return await _dbContext.Caregivers
            .AsNoTracking()
            .Where(c => c.ConsumerId == consumerId)
            .OrderBy(c => c.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task DeleteAsync(CaregiverEntity caregiver)
    {
        var caregiverId = caregiver.Id;

        await using var transaction = await _dbContext.Database.BeginTransactionAsync();

        // A FK dos refresh tokens usa DeleteBehavior.Restrict: sem apagá-los antes, o delete do cuidador falharia.
        await _dbContext.CaregiversRefreshTokens
            .Where(token => token.CaregiverId == caregiverId)
            .ExecuteDeleteAsync();

        _dbContext.Caregivers.Remove(caregiver);
        await _dbContext.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
