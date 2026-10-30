using Microsoft.EntityFrameworkCore;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;
using Velum.Infra.DataBase;

namespace Velum.Infra.Repository;

public class ConsumerRepository(AppDbContext dbContext) : IConsumerRepository
{
    public async Task<Guid> CreateAsync(ConsumerEntity consumer)
    {
        var response = await dbContext.Consumers.AddAsync(consumer);
        await dbContext.SaveChangesAsync();
        return response.Entity.Id ??  Guid.Empty;
    }

    public async Task<ConsumerEntity> FindByEmailAsync(string email)
    {
        var response = await dbContext.Consumers.FirstOrDefaultAsync(u => u.Email == email);
        return response;
    }

    public async Task<ConsumerEntity> FindByIdAsync(Guid userId)
    {
        var response = await dbContext.Consumers.FirstOrDefaultAsync(u => u.Id == userId);
        return response;
    }
}