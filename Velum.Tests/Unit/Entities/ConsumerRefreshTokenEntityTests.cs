using FluentAssertions;
using Velum.Domain.Entities;
using Velum.Domain.Functions.Errors;

namespace Velum.Tests.Unit.Entities;

public class ConsumerRefreshTokenEntityTests
{
    [Fact]
    public void Constructor_ShouldInitializeProperties_WhenParametersAreValid()
    {
        // Arrange
        var userId = Guid.NewGuid();
        const string tokenHash = "token_hash_value_123";
        const int expiresInDays = 7;
        var expectedExpiration = DateTime.UtcNow.AddDays(expiresInDays);

        // Act
        var refreshToken = new ConsumerRefreshTokenEntity(userId, tokenHash, expiresInDays);

        // Assert
        refreshToken.Id.Should().NotBeEmpty();
        refreshToken.UserId.Should().Be(userId);
        refreshToken.TokenHash.Should().Be(tokenHash);
        refreshToken.IsRevoked.Should().BeFalse();
        refreshToken.ExpiresAtUtc.Kind.Should().Be(DateTimeKind.Utc);
        refreshToken.ExpiresAtUtc.Should().BeCloseTo(expectedExpiration, TimeSpan.FromSeconds(5));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10)]
    public void Constructor_ShouldThrowRefreshTokenHasExpired_WhenExpiresInDaysIsZeroOrNegative(int invalidExpiresInDays)
    {
        // Act
        var act = () => new ConsumerRefreshTokenEntity(Guid.NewGuid(), "hash", invalidExpiresInDays);

        // Assert
        act.Should().Throw<RefreshTokenHasExpired>();
    }

    [Fact]
    public void IsValid_ShouldReturnTrue_WhenTokenIsNotRevokedAndNotExpired()
    {
        // Arrange & Act
        var refreshToken = new ConsumerRefreshTokenEntity(Guid.NewGuid(), "hash", 7);

        // Assert
        refreshToken.IsValid().Should().BeTrue();
    }

    [Fact]
    public void IsValid_ShouldReturnFalse_WhenTokenIsRevoked()
    {
        // Arrange
        var refreshToken = new ConsumerRefreshTokenEntity(Guid.NewGuid(), "hash", 7);

        // Act
        refreshToken.Revoke();

        // Assert
        refreshToken.IsValid().Should().BeFalse();
        refreshToken.IsRevoked.Should().BeTrue();
    }

    [Fact]
    public void Revoke_ShouldSetIsRevokedToTrue()
    {
        // Arrange
        var refreshToken = new ConsumerRefreshTokenEntity(Guid.NewGuid(), "hash", 7);

        // Act
        refreshToken.Revoke();

        // Assert
        refreshToken.IsRevoked.Should().BeTrue();
    }
}
