using Velum.Domain.Entities;

namespace Velum.Domain.Interfaces.Repository;

public interface ICaregiverRefreshTokenRepository
{
    Task<CaregiverRefreshTokenEntity> FindByHashAsync(string hashToken);
    Task CreateAsync(CaregiverRefreshTokenEntity caregiverRefresh);
    Task UpdateAsync(CaregiverRefreshTokenEntity caregiverRefresh);
    Task RotateAsync(CaregiverRefreshTokenEntity currentCaregiverToken, CaregiverRefreshTokenEntity newCarevierToken);
    Task TryConsumeAsync(string hashToken, CaregiverRefreshTokenEntity newCarevierToken);
    
}