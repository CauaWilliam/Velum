using Velum.Domain.Entities;

namespace Velum.Tests.Entities;

public class ConsumerRefreshTokenEntityTests
{
    [Fact]
    public void Constructor_WithValidParameters_InitializesUserProperties()
    {
        //Arrange
        Guid expectedUserId = Guid.NewGuid();
        string expectedTokenHash = "23l1jksjlçajdasiudhmc_123@@#3asd";
        int expiresInDays = 10;
        DateTime expectedExpiration = DateTime.UtcNow.AddDays(expiresInDays);

        //Act
        var refreshToken = new ConsumerRefreshTokenEntity(expectedUserId, expectedTokenHash, expiresInDays);
        
        //Assert
        Assert.Equal(expectedUserId, refreshToken.UserId);
        Assert.Equal(expectedTokenHash, refreshToken.TokenHash);
        Assert.Equal(DateTimeKind.Utc, refreshToken.ExpiresAtUtc.Kind);
        Assert.True((refreshToken.ExpiresAtUtc - expectedExpiration).Duration() < TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void RefreshTokenIsValid_IsNotRevokedOrExpired_ReturnsTrue()
    {
        //Arrange
        Guid userId = Guid.NewGuid();
        string tokenHash = "validtokenHash";
        int expiresInDays = 10;

        //Act
        var refreshToken = new ConsumerRefreshTokenEntity(userId, tokenHash, expiresInDays);
        
        //Assert
        Assert.True(refreshToken.IsValid());
    }

    [Fact]
    public void SetTokenIsRevoe_ReturnsTrue()
    {
        //Arrange
        Guid userId = Guid.NewGuid();
        string tokenHash = "validtokenHash";
        int expiresInDays = 10;
        
        //Act
        var refreshToken = new ConsumerRefreshTokenEntity(userId, tokenHash, expiresInDays);
        refreshToken.Revoke();
        
        //Assert
        Assert.True(refreshToken.IsRevoked);
    }
}