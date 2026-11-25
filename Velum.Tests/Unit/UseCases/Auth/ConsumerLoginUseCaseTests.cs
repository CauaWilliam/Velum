using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Configuration;
using Moq;
using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces;
using Velum.Application.UseCase.Auth.Login;
using Velum.Application.UseCase.Auth.Login.dto;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces;
using Velum.Domain.Interfaces.Repository;
using Velum.Tests.Unit.Common;

namespace Velum.Tests.Unit.UseCases.Auth;

public class ConsumerLoginUseCaseTests
{
    private readonly Mock<IConsumerRepository> _consumerRepositoryMock = new();
    private readonly Mock<IValidator<LoginDto>> _validatorMock = new();
    private readonly Mock<ITokenManager> _tokenManagerMock = new();
    private readonly Mock<IPasswordHasher> _passwordHasherMock = new();
    private readonly Mock<IConsumerRefreshTokenRepository> _refreshTokenRepositoryMock = new();
    private readonly IConfiguration _configuration = TestConfigurationFactory.Create();

    private ConsumerLoginUseCase CreateSut()
    {
        return new ConsumerLoginUseCase(
            _consumerRepositoryMock.Object,
            _validatorMock.Object,
            _tokenManagerMock.Object,
            _passwordHasherMock.Object,
            _configuration,
            _refreshTokenRepositoryMock.Object
        );
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnTokens_WhenCredentialsAreValid()
    {
        // Arrange
        var dto = new LoginDto { Email = "consumer@example.com", Password = "ValidPassword123" };
        var consumer = new ConsumerEntity("Consumer Test", dto.Email, "hashed_password", Role.Consumer);

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _consumerRepositoryMock
            .Setup(r => r.FindByEmailAsync(dto.Email))
            .ReturnsAsync(consumer);

        _passwordHasherMock
            .Setup(h => h.VerifyHashedPassword(dto.Password, consumer.PasswordHash))
            .Returns(true);

        _tokenManagerMock
            .Setup(t => t.GenerateToken(consumer))
            .Returns("access_token_123");

        _tokenManagerMock
            .Setup(t => t.GenerateRefreshToken())
            .Returns("refresh_token_123");

        _tokenManagerMock
            .Setup(t => t.HashToken("refresh_token_123"))
            .Returns("hashed_refresh_token_123");

        var sut = CreateSut();

        // Act
        var result = await sut.LoginAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.AccessToken.Should().Be("access_token_123");
        result.RefreshToken.Should().Be("refresh_token_123");

        _validatorMock.Verify(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()), Times.Once);
        _consumerRepositoryMock.Verify(r => r.FindByEmailAsync(dto.Email), Times.Once);
        _passwordHasherMock.Verify(h => h.VerifyHashedPassword(dto.Password, consumer.PasswordHash), Times.Once);
        _tokenManagerMock.Verify(t => t.GenerateToken(consumer), Times.Once);
        _tokenManagerMock.Verify(t => t.GenerateRefreshToken(), Times.Once);
        _refreshTokenRepositoryMock.Verify(r => r.CreateAsync(It.Is<ConsumerRefreshTokenEntity>(t =>
            t.UserId == consumer.Id &&
            t.TokenHash == "hashed_refresh_token_123"
        )), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_ShouldThrowValidationException_WhenDtoIsInvalid()
    {
        // Arrange
        var dto = new LoginDto { Email = string.Empty, Password = string.Empty };
        var validationFailures = new[] { new ValidationFailure("Email", "Email é obrigatório") };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(validationFailures));

        var sut = CreateSut();

        // Act
        var act = () => sut.LoginAsync(dto);

        // Assert
        await act.Should().ThrowAsync<ValidationException>();
        _consumerRepositoryMock.Verify(r => r.FindByEmailAsync(It.IsAny<string>()), Times.Never);
        _refreshTokenRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<ConsumerRefreshTokenEntity>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_ShouldThrowCredentialsAreInvalid_WhenUserDoesNotExist()
    {
        // Arrange
        var dto = new LoginDto { Email = "notfound@example.com", Password = "password123" };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _consumerRepositoryMock
            .Setup(r => r.FindByEmailAsync(dto.Email))
            .ReturnsAsync((ConsumerEntity)null!);

        var sut = CreateSut();

        // Act
        var act = () => sut.LoginAsync(dto);

        // Assert
        await act.Should().ThrowAsync<CredentialsAreInvalid>();
        _passwordHasherMock.Verify(h => h.VerifyHashedPassword(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        _refreshTokenRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<ConsumerRefreshTokenEntity>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_ShouldThrowCredentialsAreInvalid_WhenPasswordIsIncorrect()
    {
        // Arrange
        var dto = new LoginDto { Email = "consumer@example.com", Password = "wrong_password" };
        var consumer = new ConsumerEntity("Consumer Test", dto.Email, "correct_hash", Role.Consumer);

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _consumerRepositoryMock
            .Setup(r => r.FindByEmailAsync(dto.Email))
            .ReturnsAsync(consumer);

        _passwordHasherMock
            .Setup(h => h.VerifyHashedPassword(dto.Password, consumer.PasswordHash))
            .Returns(false);

        var sut = CreateSut();

        // Act
        var act = () => sut.LoginAsync(dto);

        // Assert
        await act.Should().ThrowAsync<CredentialsAreInvalid>();
        _tokenManagerMock.Verify(t => t.GenerateToken(It.IsAny<IUser>()), Times.Never);
        _refreshTokenRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<ConsumerRefreshTokenEntity>()), Times.Never);
    }
}
