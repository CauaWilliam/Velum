using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces;
using Velum.Application.UseCases.Auth.Logout;
using Velum.Application.UseCases.Auth.Logout.dto;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Tests.Unit.UseCases.Auth;

public class LogoutUseCaseTests
{
    private readonly Mock<IValidator<LogoutDto>> _validatorMock = new();
    private readonly Mock<ITokenManager> _tokenManagerMock = new();
    private readonly Mock<IConsumerRefreshTokenRepository> _consumerRefreshTokenRepositoryMock = new();
    private readonly Mock<ICaregiverRefreshTokenRepository> _caregiverRefreshTokenRepositoryMock = new();

    private LogoutUseCase CreateSut()
    {
        return new LogoutUseCase(
            _validatorMock.Object,
            _tokenManagerMock.Object,
            _consumerRefreshTokenRepositoryMock.Object,
            _caregiverRefreshTokenRepositoryMock.Object
        );
    }

    [Fact]
    public async Task HandleAsync_ShouldRevokeToken_WhenConsumerTokenExists()
    {
        // Arrange
        var dto = new LogoutDto { RefreshToken = "valid_consumer_refresh_token" };
        const string tokenHash = "hashed_consumer_token";
        var consumerToken = new ConsumerRefreshTokenEntity(Guid.NewGuid(), tokenHash, 7);

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _tokenManagerMock
            .Setup(t => t.HashToken(dto.RefreshToken))
            .Returns(tokenHash);

        _consumerRefreshTokenRepositoryMock
            .Setup(r => r.FindByHashAsync(tokenHash))
            .ReturnsAsync(consumerToken);

        _consumerRefreshTokenRepositoryMock
            .Setup(r => r.UpdateAsync(consumerToken))
            .Returns(Task.CompletedTask);

        var sut = CreateSut();

        // Act
        await sut.HandleAsync(dto);

        // Assert
        consumerToken.IsRevoked.Should().BeTrue();
        _consumerRefreshTokenRepositoryMock.Verify(r => r.UpdateAsync(consumerToken), Times.Once);
        _caregiverRefreshTokenRepositoryMock.Verify(r => r.FindByHashAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldRevokeToken_WhenCaregiverTokenExists()
    {
        // Arrange
        var dto = new LogoutDto { RefreshToken = "valid_caregiver_refresh_token" };
        const string tokenHash = "hashed_caregiver_token";
        var caregiverToken = new CaregiverRefreshTokenEntity(Guid.NewGuid(), tokenHash, 7);

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _tokenManagerMock
            .Setup(t => t.HashToken(dto.RefreshToken))
            .Returns(tokenHash);

        _consumerRefreshTokenRepositoryMock
            .Setup(r => r.FindByHashAsync(tokenHash))
            .ReturnsAsync((ConsumerRefreshTokenEntity)null!);

        _caregiverRefreshTokenRepositoryMock
            .Setup(r => r.FindByHashAsync(tokenHash))
            .ReturnsAsync(caregiverToken);

        _caregiverRefreshTokenRepositoryMock
            .Setup(r => r.UpdateAsync(caregiverToken))
            .Returns(Task.CompletedTask);

        var sut = CreateSut();

        // Act
        await sut.HandleAsync(dto);

        // Assert
        caregiverToken.IsRevoked.Should().BeTrue();
        _caregiverRefreshTokenRepositoryMock.Verify(r => r.UpdateAsync(caregiverToken), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowValidationException_WhenDtoIsInvalid()
    {
        // Arrange
        var dto = new LogoutDto { RefreshToken = string.Empty };
        var validationFailures = new[] { new ValidationFailure("RefreshToken", "O refresh token é obrigatório") };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(validationFailures));

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(dto);

        // Assert
        await act.Should().ThrowAsync<ValidationException>();
        _consumerRefreshTokenRepositoryMock.Verify(r => r.FindByHashAsync(It.IsAny<string>()), Times.Never);
        _caregiverRefreshTokenRepositoryMock.Verify(r => r.FindByHashAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowRefreshTokenIsInvalid_WhenTokenNotFoundInAnyRepository()
    {
        // Arrange
        var dto = new LogoutDto { RefreshToken = "non_existent_token" };
        const string tokenHash = "hashed_non_existent";

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _tokenManagerMock
            .Setup(t => t.HashToken(dto.RefreshToken))
            .Returns(tokenHash);

        _consumerRefreshTokenRepositoryMock
            .Setup(r => r.FindByHashAsync(tokenHash))
            .ReturnsAsync((ConsumerRefreshTokenEntity)null!);

        _caregiverRefreshTokenRepositoryMock
            .Setup(r => r.FindByHashAsync(tokenHash))
            .ReturnsAsync((CaregiverRefreshTokenEntity)null!);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(dto);

        // Assert
        await act.Should().ThrowAsync<RefreshTokenIsInvalid>();
    }
}
