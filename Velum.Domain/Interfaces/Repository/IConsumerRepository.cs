using Velum.Domain.Entities;

namespace Velum.Domain.Interfaces.Repository;

public interface IConsumerRepository
{
    Task<Guid> CreateAsync(ConsumerEntity consumer);
    Task<ConsumerEntity> FindByEmailAsync(string email);
    Task<ConsumerEntity> FindByIdAsync(Guid userId);
}