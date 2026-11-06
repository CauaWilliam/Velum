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
using ComponentValidationException = System.ComponentModel.DataAnnotations.ValidationException;

namespace Velum.Tests.Unit.UseCases.Auth;

public class CaregiverLoginUseCaseTests
{
    private readonly Mock<IValidator<LoginDto>> _validatorMock = new();
    private readonly Mock<ICaregiverRepository> _caregiverRepositoryMock = new();
    private readonly Mock<ITokenManager> _tokenManagerMock = new();
    private readonly Mock<IPasswordHasher> _passwordHasherMock = new();
    private readonly Mock<ICaregiverRefreshTokenRepository> _caregiverRefreshTokenRepositoryMock = new();
    private readonly IConfiguration _configuration = TestConfigurationFactory.Create();

    private CaregiverLoginUseCase CreateSut()
    {
        return new CaregiverLoginUseCase(
            _validatorMock.Object,
            _caregiverRepositoryMock.Object,
            _tokenManagerMock.Object,
            _passwordHasherMock.Object,
            _configuration,
            _caregiverRefreshTokenRepositoryMock.Object
        );
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnTokens_WhenCredentialsAreValid()
    {
        // Arrange
        var dto = new LoginDto { Email = "caregiver@example.com", Password = "ValidPassword123" };
        var caregiver = new CaregiverEntity("Caregiver Test", dto.Email, Guid.NewGuid(), "hashed_password", Role.Caregiver);

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _caregiverRepositoryMock
            .Setup(r => r.FindByEmailAsync(dto.Email))
            .ReturnsAsync(caregiver);

        _passwordHasherMock
            .Setup(h => h.VerifyHashedPassword(dto.Password, caregiver.PasswordHash))
            .Returns(true);

        _tokenManagerMock
            .Setup(t => t.GenerateToken(caregiver))
            .Returns("caregiver_access_token");

        _tokenManagerMock
            .Setup(t => t.GenerateRefreshToken())
            .Returns("caregiver_refresh_token");

        _tokenManagerMock
            .Setup(t => t.HashToken("caregiver_refresh_token"))
            .Returns("caregiver_hashed_refresh_token");

        var sut = CreateSut();

        // Act
        var result = await sut.LoginAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.acessToken.Should().Be("caregiver_access_token");
        result.refreshToken.Should().Be("caregiver_refresh_token");

        _validatorMock.Verify(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()), Times.Once);
        _caregiverRepositoryMock.Verify(r => r.FindByEmailAsync(dto.Email), Times.Once);
        _passwordHasherMock.Verify(h => h.VerifyHashedPassword(dto.Password, caregiver.PasswordHash), Times.Once);
        _tokenManagerMock.Verify(t => t.GenerateToken(caregiver), Times.Once);
        _caregiverRefreshTokenRepositoryMock.Verify(r => r.CreateAsync(It.Is<CaregiverRefreshTokenEntity>(t =>
            t.CaregiverId == caregiver.Id &&
            t.TokenHash == "caregiver_hashed_refresh_token"
        )), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_ShouldThrowValidationException_WhenDtoIsInvalid()
    {
        // Arrange
        var dto = new LoginDto { Email = "", Password = "" };
        var validationFailures = new[] { new ValidationFailure("Email", "Email inválido") };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(validationFailures));

        var sut = CreateSut();

        // Act
        var act = () => sut.LoginAsync(dto);

        // Assert
        await act.Should().ThrowAsync<ComponentValidationException>();
        _caregiverRepositoryMock.Verify(r => r.FindByEmailAsync(It.IsAny<string>()), Times.Never);
        _caregiverRefreshTokenRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<CaregiverRefreshTokenEntity>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_ShouldThrowCredentialsAreInvalid_WhenCaregiverNotFound()
    {
        // Arrange
        var dto = new LoginDto { Email = "notfound@example.com", Password = "password" };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _caregiverRepositoryMock
            .Setup(r => r.FindByEmailAsync(dto.Email))
            .ReturnsAsync((CaregiverEntity)null!);

        var sut = CreateSut();

        // Act
        var act = () => sut.LoginAsync(dto);

        // Assert
        await act.Should().ThrowAsync<CredentialsAreInvalid>();
        _passwordHasherMock.Verify(h => h.VerifyHashedPassword(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_ShouldThrowCredentialsAreInvalid_WhenPasswordIsIncorrect()
    {
        // Arrange
        var dto = new LoginDto { Email = "caregiver@example.com", Password = "wrong_password" };
        var caregiver = new CaregiverEntity("Caregiver Test", dto.Email, Guid.NewGuid(), "hashed_password", Role.Caregiver);

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _caregiverRepositoryMock
            .Setup(r => r.FindByEmailAsync(dto.Email))
            .ReturnsAsync(caregiver);

        _passwordHasherMock
            .Setup(h => h.VerifyHashedPassword(dto.Password, caregiver.PasswordHash))
            .Returns(false);

        var sut = CreateSut();

        // Act
        var act = () => sut.LoginAsync(dto);

        // Assert
        await act.Should().ThrowAsync<CredentialsAreInvalid>();
        _tokenManagerMock.Verify(t => t.GenerateToken(It.IsAny<IUser>()), Times.Never);
    }
}
