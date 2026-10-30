using System.Linq.Expressions;
using Velum.Domain.Functions.Errors;

namespace Velum.Domain.Entities;

public class ConsumerRefreshTokenEntity
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; private set; }
    public bool IsRevoked { get; private set; }
    
    private ConsumerRefreshTokenEntity() { }

    public ConsumerRefreshTokenEntity(Guid userId, string tokenHash, int expiresInDays)
    {
        if (expiresInDays <= 0) throw new RefreshTokenHasExpired();
        
        Id = Guid.NewGuid();
        UserId = userId;
        TokenHash = tokenHash;
        ExpiresAtUtc = DateTime.UtcNow.AddDays(expiresInDays);
        IsRevoked = false;
    }

    public bool IsValid()
    {
        return !IsRevoked &&  ExpiresAtUtc > DateTime.UtcNow;
    }

    public void Revoke()
    {
        IsRevoked = true;
    }
}