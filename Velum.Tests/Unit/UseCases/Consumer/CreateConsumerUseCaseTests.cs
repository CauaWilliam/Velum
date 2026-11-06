using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using Velum.Application.Functions.Errors;
using Velum.Application.UseCase.Consumer.dto.create;
using Velum.Application.UseCase.User;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Tests.Unit.UseCases.Consumer;

public class CreateConsumerUseCaseTests
{
    private readonly Mock<IConsumerRepository> _consumerRepositoryMock = new();
    private readonly Mock<IValidator<CreateConsumerDto>> _validatorMock = new();
    private readonly Mock<IPasswordHasher> _passwordHasherMock = new();

    private CreateConsumerUseCase CreateSut()
    {
        return new CreateConsumerUseCase(
            _consumerRepositoryMock.Object,
            _validatorMock.Object,
            _passwordHasherMock.Object
        );
    }

    [Fact]
    public async Task HandleAsync_ShouldReturnCreatedUserId_WhenDataIsValid()
    {
        // Arrange
        var dto = new CreateConsumerDto
        {
            Name = "Samuel",
            Email = "samuel@gmail.com",
            Password = "Password123!",
            ConfirmedPassword = "Password123!"
        };
        const string role = "Consumer";
        var expectedUserId = Guid.NewGuid();
        const string hashedPassword = "hashed_password_123";

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _consumerRepositoryMock
            .Setup(r => r.FindByEmailAsync(dto.Email))
            .ReturnsAsync((ConsumerEntity)null!);

        _passwordHasherMock
            .Setup(h => h.HashPassword(dto.ConfirmedPassword))
            .Returns(hashedPassword);

        _consumerRepositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<ConsumerEntity>()))
            .ReturnsAsync(expectedUserId);

        var sut = CreateSut();

        // Act
        var result = await sut.HandleAsync(dto, role);

        // Assert
        result.Should().Be(expectedUserId);

        _validatorMock.Verify(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()), Times.Once);
        _consumerRepositoryMock.Verify(r => r.FindByEmailAsync(dto.Email), Times.Once);
        _passwordHasherMock.Verify(h => h.HashPassword(dto.ConfirmedPassword), Times.Once);
        _consumerRepositoryMock.Verify(r => r.CreateAsync(It.Is<ConsumerEntity>(u =>
            u.Name == dto.Name &&
            u.Email == dto.Email &&
            u.PasswordHash == hashedPassword &&
            u.UserRole == Role.Consumer
        )), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowValidationException_WhenDtoIsInvalid()
    {
        // Arrange
        var dto = new CreateConsumerDto
        {
            Name = "",
            Email = "invalid-email",
            Password = "123",
            ConfirmedPassword = "321"
        };
        var validationFailures = new[] { new ValidationFailure("Email", "Formato de email inválido") };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(validationFailures));

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(dto, "Consumer");

        // Assert
        await act.Should().ThrowAsync<ValidationException>();
        _consumerRepositoryMock.Verify(r => r.FindByEmailAsync(It.IsAny<string>()), Times.Never);
        _consumerRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<ConsumerEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowEmailAlreadyExists_WhenEmailAlreadyRegistered()
    {
        // Arrange
        var dto = new CreateConsumerDto
        {
            Name = "Samuel",
            Email = "samuel@gmail.com",
            Password = "Password123!",
            ConfirmedPassword = "Password123!"
        };
        var existingUser = new ConsumerEntity(dto.Name, dto.Email, "existing_hash", Role.Consumer);

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _consumerRepositoryMock
            .Setup(r => r.FindByEmailAsync(dto.Email))
            .ReturnsAsync(existingUser);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(dto, "Consumer");

        // Assert
        await act.Should().ThrowAsync<EmailAlreadyExists>();
        _passwordHasherMock.Verify(h => h.HashPassword(It.IsAny<string>()), Times.Never);
        _consumerRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<ConsumerEntity>()), Times.Never);
    }

    [Theory]
    [InlineData("Caregiver")]
    [InlineData("Admin")]
    [InlineData("InvalidRole")]
    [InlineData("")]
    public async Task HandleAsync_ShouldThrowRoleInvalid_WhenRoleIsNotConsumer(string invalidRole)
    {
        // Arrange
        var dto = new CreateConsumerDto
        {
            Name = "Samuel",
            Email = "samuel@gmail.com",
            Password = "Password123!",
            ConfirmedPassword = "Password123!"
        };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _consumerRepositoryMock
            .Setup(r => r.FindByEmailAsync(dto.Email))
            .ReturnsAsync((ConsumerEntity)null!);

        _passwordHasherMock
            .Setup(h => h.HashPassword(dto.ConfirmedPassword))
            .Returns("hashed_password");

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(dto, invalidRole);

        // Assert
        await act.Should().ThrowAsync<RoleInvalid>();
        _consumerRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<ConsumerEntity>()), Times.Never);
    }
}
