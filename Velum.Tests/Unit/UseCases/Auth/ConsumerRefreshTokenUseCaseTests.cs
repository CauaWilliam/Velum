using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Configuration;
using Moq;
using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces;
using Velum.Application.UseCase.Auth.Refresh;
using Velum.Application.UseCase.Auth.Refresh.dto;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces;
using Velum.Domain.Interfaces.Repository;
using Velum.Tests.Unit.Common;

namespace Velum.Tests.Unit.UseCases.Auth;

public class ConsumerRefreshTokenUseCaseTests
{
    private readonly Mock<ITokenManager> _tokenManagerMock = new();
    private readonly Mock<IConsumerRepository> _consumerRepositoryMock = new();
    private readonly Mock<IConsumerRefreshTokenRepository> _refreshTokenRepositoryMock = new();
    private readonly Mock<IValidator<RefreshTokenDto>> _validatorMock = new();
    private readonly IConfiguration _configuration = TestConfigurationFactory.Create();

    private ConsumerRefreshTokenUseCase CreateSut()
    {
        return new ConsumerRefreshTokenUseCase(
            _tokenManagerMock.Object,
            _consumerRepositoryMock.Object,
            _configuration,
            _refreshTokenRepositoryMock.Object,
            _validatorMock.Object
        );
    }

    [Fact]
    public async Task RefreshAsync_ShouldReturnNewTokens_WhenCurrentTokenIsValid()
    {
        // Arrange
        var dto = new RefreshTokenDto { RefreshToken = "valid_current_refresh_token" };
        const string currentHash = "hashed_current_refresh_token";

        var user = new ConsumerEntity("Consumer", "consumer@example.com", "hash", Role.Consumer);
        var storedToken = new ConsumerRefreshTokenEntity(user.Id!.Value, currentHash, 7);

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _tokenManagerMock
            .Setup(t => t.HashToken(dto.RefreshToken))
            .Returns(currentHash);

        _refreshTokenRepositoryMock
            .Setup(r => r.FindByHashAsync(currentHash))
            .ReturnsAsync(storedToken);

        _consumerRepositoryMock
            .Setup(r => r.FindByIdAsync(storedToken.UserId))
            .ReturnsAsync(user);

        _tokenManagerMock
            .Setup(t => t.GenerateRefreshToken())
            .Returns("new_refresh_token");

        _tokenManagerMock
            .Setup(t => t.HashToken("new_refresh_token"))
            .Returns("new_hashed_token");

        _tokenManagerMock
            .Setup(t => t.GenerateToken(user))
            .Returns("new_access_token");

        _refreshTokenRepositoryMock
            .Setup(r => r.RotateAsync(It.IsAny<ConsumerRefreshTokenEntity>(), It.IsAny<ConsumerRefreshTokenEntity>()))
            .Returns(Task.CompletedTask);

        var sut = CreateSut();

        // Act
        var result = await sut.RefreshAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.AccessToken.Should().Be("new_access_token");
        result.RefreshToken.Should().Be("new_refresh_token");

        storedToken.IsRevoked.Should().BeTrue();
        _refreshTokenRepositoryMock.Verify(r => r.RotateAsync(
            storedToken,
            It.Is<ConsumerRefreshTokenEntity>(t => t.UserId == storedToken.UserId && t.TokenHash == "new_hashed_token")
        ), Times.Once);
    }

    [Fact]
    public async Task RefreshAsync_ShouldThrowValidationException_WhenDtoIsInvalid()
    {
        // Arrange
        var dto = new RefreshTokenDto { RefreshToken = string.Empty };
        var validationFailures = new[] { new ValidationFailure("RefreshToken", "Token é obrigatório") };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(validationFailures));

        var sut = CreateSut();

        // Act
        var act = () => sut.RefreshAsync(dto);

        // Assert
        await act.Should().ThrowAsync<ValidationException>();
        _refreshTokenRepositoryMock.Verify(r => r.FindByHashAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task RefreshAsync_ShouldThrowRefreshTokenIsInvalid_WhenStoredTokenNotFound()
    {
        // Arrange
        var dto = new RefreshTokenDto { RefreshToken = "unknown_token" };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _tokenManagerMock
            .Setup(t => t.HashToken(dto.RefreshToken))
            .Returns("unknown_hash");

        _refreshTokenRepositoryMock
            .Setup(r => r.FindByHashAsync("unknown_hash"))
            .ReturnsAsync((ConsumerRefreshTokenEntity)null!);

        var sut = CreateSut();

        // Act
        var act = () => sut.RefreshAsync(dto);

        // Assert
        await act.Should().ThrowAsync<RefreshTokenIsInvalid>();
        _consumerRepositoryMock.Verify(r => r.FindByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task RefreshAsync_ShouldThrowRefreshTokenIsInvalid_WhenStoredTokenIsAlreadyRevoked()
    {
        // Arrange
        var dto = new RefreshTokenDto { RefreshToken = "revoked_token" };
        const string currentHash = "revoked_hash";

        var storedToken = new ConsumerRefreshTokenEntity(Guid.NewGuid(), currentHash, 7);
        storedToken.Revoke(); // Already revoked

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _tokenManagerMock
            .Setup(t => t.HashToken(dto.RefreshToken))
            .Returns(currentHash);

        _refreshTokenRepositoryMock
            .Setup(r => r.FindByHashAsync(currentHash))
            .ReturnsAsync(storedToken);

        var sut = CreateSut();

        // Act
        var act = () => sut.RefreshAsync(dto);

        // Assert
        await act.Should().ThrowAsync<RefreshTokenIsInvalid>();
        _consumerRepositoryMock.Verify(r => r.FindByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task RefreshAsync_ShouldThrowRefreshTokenIsInvalid_WhenUserNotFound()
    {
        // Arrange
        var dto = new RefreshTokenDto { RefreshToken = "valid_token" };
        const string currentHash = "valid_hash";

        var storedToken = new ConsumerRefreshTokenEntity(Guid.NewGuid(), currentHash, 7);

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _tokenManagerMock
            .Setup(t => t.HashToken(dto.RefreshToken))
            .Returns(currentHash);

        _refreshTokenRepositoryMock
            .Setup(r => r.FindByHashAsync(currentHash))
            .ReturnsAsync(storedToken);

        _consumerRepositoryMock
            .Setup(r => r.FindByIdAsync(storedToken.UserId))
            .ReturnsAsync((ConsumerEntity)null!);

        var sut = CreateSut();

        // Act
        var act = () => sut.RefreshAsync(dto);

        // Assert
        await act.Should().ThrowAsync<RefreshTokenIsInvalid>();
        _refreshTokenRepositoryMock.Verify(r => r.RotateAsync(It.IsAny<ConsumerRefreshTokenEntity>(), It.IsAny<ConsumerRefreshTokenEntity>()), Times.Never);
    }
}
