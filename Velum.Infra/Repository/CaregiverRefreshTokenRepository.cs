using Microsoft.EntityFrameworkCore;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;
using Velum.Infra.DataBase;
using Velum.Infra.Functions.Errors;

namespace Velum.Infra.Repository;

public class CaregiverRefreshTokenRepository(AppDbContext _dbContext): ICaregiverRefreshTokenRepository
{
    public async Task<CaregiverRefreshTokenEntity> FindByHashAsync(string hashToken)
    {
        var response = await _dbContext.CaregiversRefreshTokens.FirstOrDefaultAsync(token => token.TokenHash == hashToken);
        return response;
    }

    public async Task CreateAsync(CaregiverRefreshTokenEntity caregiverRefresh)
    {
        await _dbContext.CaregiversRefreshTokens.AddAsync(caregiverRefresh);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(CaregiverRefreshTokenEntity caregiverRefresh)
    {
        _dbContext.CaregiversRefreshTokens.Update(caregiverRefresh);
        await _dbContext.SaveChangesAsync();
    }

    public async Task RotateAsync(CaregiverRefreshTokenEntity currentCaregiverToken, CaregiverRefreshTokenEntity newCarevierToken)
    {
        _dbContext.CaregiversRefreshTokens.Update(currentCaregiverToken);
        await _dbContext.CaregiversRefreshTokens.AddAsync(newCarevierToken);
        await _dbContext.SaveChangesAsync();
    }

    public async Task TryConsumeAsync(string hashToken, CaregiverRefreshTokenEntity newCarevierToken)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync();

        var affectedRows = await _dbContext.CaregiversRefreshTokens
            .Where(token => token.TokenHash == hashToken && !token.IsRevoked && token.ExpiresAtUtc > DateTime.UtcNow)
            .ExecuteUpdateAsync(setters => setters.SetProperty(token => token.IsRevoked, true));

        if (affectedRows == 0) throw new InfraRefreshTokenIsInvalid();
        
        await _dbContext.CaregiversRefreshTokens.AddAsync(newCarevierToken);
        await _dbContext.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}