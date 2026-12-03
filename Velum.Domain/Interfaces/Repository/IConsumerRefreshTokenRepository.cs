using Velum.Domain.Entities;

namespace Velum.Domain.Interfaces.Repository;

public interface IConsumerRefreshTokenRepository
{
   Task<ConsumerRefreshTokenEntity> FindByHashAsync(string hashToken);
   Task CreateAsync(ConsumerRefreshTokenEntity consumerRefreshToken);
   Task UpdateAsync(ConsumerRefreshTokenEntity consumerRefreshToken);
   Task RotateAsync(ConsumerRefreshTokenEntity currentConsumerToken, ConsumerRefreshTokenEntity newConsumerToken);
   Task TryConsumeAsync(string hashToken, ConsumerRefreshTokenEntity newConsumerToken);
   
}