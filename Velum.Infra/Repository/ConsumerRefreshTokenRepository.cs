using Microsoft.EntityFrameworkCore;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;
using Velum.Infra.DataBase;

namespace Velum.Infra.Repository;

public class ConsumerRefreshTokenRepository(AppDbContext _dbContext) : IConsumerRefreshTokenRepository
{
    public async Task<ConsumerRefreshTokenEntity> FindByHashAsync(string hashToken)
    {
        var response = await _dbContext.ConsumersRefreshTokens.FirstOrDefaultAsync(token => token.TokenHash == hashToken);
        return response;
    }

    public async Task CreateAsync(ConsumerRefreshTokenEntity consumerRefreshToken)
    {
        await _dbContext.ConsumersRefreshTokens.AddAsync(consumerRefreshToken);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(ConsumerRefreshTokenEntity consumerRefreshToken)
    {
        _dbContext.ConsumersRefreshTokens.Update(consumerRefreshToken);
        await _dbContext.SaveChangesAsync();
    }

    public async Task RotateAsync(ConsumerRefreshTokenEntity currentConsumerToken, ConsumerRefreshTokenEntity newConsumerToken)
    {
        _dbContext.ConsumersRefreshTokens.Update(currentConsumerToken);
        await _dbContext.ConsumersRefreshTokens.AddAsync(newConsumerToken);
        await _dbContext.SaveChangesAsync();
    }
}