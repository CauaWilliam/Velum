using Velum.Application.Functions.Errors;
using Velum.Domain.Functions.Errors;

namespace Velum.Domain.Entities;

public class CaregiverRefreshTokenEntity
{
    public Guid Id { get; private set; }
    public Guid CaregiverId { get; private set; }
    public CaregiverEntity? Caregiver { get; set; }
    public string TokenHash { get; private set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; private set; }
    public bool IsRevoked { get; private set; }
    
    private CaregiverRefreshTokenEntity() { }

    public CaregiverRefreshTokenEntity(Guid caregiverId, string tokenHash, int expiresInDays)
    {
        if (expiresInDays <= 0) throw new RefreshTokenHasExpired();
        
        Id = Guid.NewGuid();
        CaregiverId = caregiverId;
        TokenHash = tokenHash;
        ExpiresAtUtc = DateTime.UtcNow.AddDays(expiresInDays);
        IsRevoked = false;
    }

    public bool IsValid()
    {
        return !IsRevoked && ExpiresAtUtc > DateTime.UtcNow;
    }
    
    public void Revoke()
    {
        IsRevoked = true;
    }
}