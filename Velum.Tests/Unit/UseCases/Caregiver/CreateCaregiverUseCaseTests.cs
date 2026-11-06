using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using Velum.Application.Functions.Errors;
using Velum.Application.UseCase.Caregiver;
using Velum.Application.UseCase.Caregiver.dto.Create;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Tests.Unit.UseCases.Caregiver;

public class CreateCaregiverUseCaseTests
{
    private readonly Mock<IValidator<CreateCaregiverDto>> _validatorMock = new();
    private readonly Mock<ICaregiverRepository> _caregiverRepositoryMock = new();
    private readonly Mock<IPasswordHasher> _passwordHasherMock = new();

    private CreateCaregiverUseCase CreateSut()
    {
        return new CreateCaregiverUseCase(
            _validatorMock.Object,
            _caregiverRepositoryMock.Object,
            _passwordHasherMock.Object
        );
    }

    [Fact]
    public async Task HandleAsync_ShouldReturnCreatedCaregiverId_WhenDataIsValid()
    {
        // Arrange
        var dto = new CreateCaregiverDto
        {
            Name = "Caregiver User",
            Email = "caregiver@example.com",
            Password = "Password123!",
            ConfirmedPassword = "Password123!"
        };
        const string role = "Caregiver";
        var consumerId = Guid.NewGuid();
        var expectedCaregiverId = Guid.NewGuid();
        const string hashedPassword = "hashed_caregiver_password";

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _caregiverRepositoryMock
            .Setup(r => r.FindByEmailAsync(dto.Email))
            .ReturnsAsync((CaregiverEntity)null!);

        _passwordHasherMock
            .Setup(h => h.HashPassword(dto.ConfirmedPassword))
            .Returns(hashedPassword);

        _caregiverRepositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<CaregiverEntity>()))
            .ReturnsAsync(expectedCaregiverId);

        var sut = CreateSut();

        // Act
        var result = await sut.HandleAsync(dto, role, consumerId);

        // Assert
        result.Should().Be(expectedCaregiverId);

        _validatorMock.Verify(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()), Times.Once);
        _caregiverRepositoryMock.Verify(r => r.FindByEmailAsync(dto.Email), Times.Once);
        _passwordHasherMock.Verify(h => h.HashPassword(dto.ConfirmedPassword), Times.Once);
        _caregiverRepositoryMock.Verify(r => r.CreateAsync(It.Is<CaregiverEntity>(u =>
            u.Name == dto.Name &&
            u.Email == dto.Email &&
            u.ConsumerId == consumerId &&
            u.PasswordHash == hashedPassword &&
            u.UserRole == Role.Caregiver
        )), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowValidationException_WhenDtoIsInvalid()
    {
        // Arrange
        var dto = new CreateCaregiverDto { Name = "", Email = "invalid", Password = "123", ConfirmedPassword = "321" };
        var validationFailures = new[] { new ValidationFailure("Email", "Formato de email inválido") };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(validationFailures));

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(dto, "Caregiver", Guid.NewGuid());

        // Assert
        await act.Should().ThrowAsync<ValidationException>();
        _caregiverRepositoryMock.Verify(r => r.FindByEmailAsync(It.IsAny<string>()), Times.Never);
        _caregiverRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<CaregiverEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowEmailAlreadyExists_WhenEmailAlreadyRegistered()
    {
        // Arrange
        var dto = new CreateCaregiverDto
        {
            Name = "Caregiver",
            Email = "caregiver@example.com",
            Password = "Password123!",
            ConfirmedPassword = "Password123!"
        };
        var existingCaregiver = new CaregiverEntity(dto.Name, dto.Email, Guid.NewGuid(), "hash", Role.Caregiver);

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _caregiverRepositoryMock
            .Setup(r => r.FindByEmailAsync(dto.Email))
            .ReturnsAsync(existingCaregiver);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(dto, "Caregiver", Guid.NewGuid());

        // Assert
        await act.Should().ThrowAsync<EmailAlreadyExists>();
        _caregiverRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<CaregiverEntity>()), Times.Never);
    }

    [Theory]
    [InlineData("Consumer")]
    [InlineData("Admin")]
    [InlineData("Invalid")]
    [InlineData("")]
    public async Task HandleAsync_ShouldThrowRoleInvalid_WhenRoleIsNotCaregiver(string invalidRole)
    {
        // Arrange
        var dto = new CreateCaregiverDto
        {
            Name = "Caregiver",
            Email = "caregiver@example.com",
            Password = "Password123!",
            ConfirmedPassword = "Password123!"
        };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _caregiverRepositoryMock
            .Setup(r => r.FindByEmailAsync(dto.Email))
            .ReturnsAsync((CaregiverEntity)null!);

        _passwordHasherMock
            .Setup(h => h.HashPassword(dto.ConfirmedPassword))
            .Returns("hash");

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(dto, invalidRole, Guid.NewGuid());

        // Assert
        await act.Should().ThrowAsync<RoleInvalid>();
        _caregiverRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<CaregiverEntity>()), Times.Never);
    }
}
