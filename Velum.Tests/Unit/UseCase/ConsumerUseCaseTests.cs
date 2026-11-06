using FluentValidation;
using FluentValidation.Results;
using Moq;
using Velum.Application.Interfaces.UseCases.Users;
using Velum.Application.UseCase.User;
using Velum.Application.UseCase.Consumer.dto.create;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Tests.UseCase;

public class ConsumerUseCaseTests()
{
    [Fact]
    public async Task HandleAsync_ShouldReturnsCreatedUserId()
    {
        //Arrange
        var dto = new CreateConsumerDto
        {
            Name = "Samuel",
            Email = "samuel@gmail.com",
            Password = "123456",
            ConfirmedPassword = "123456"
        };
        string role = "Consumer";
        Guid expectedUserId = Guid.NewGuid();
        string hashedPassword = "hashedPassword";

        var validatorMock = new Mock<IValidator<CreateConsumerDto>>();
        validatorMock
            .Setup(v => v.ValidateAsync(dto, default))
            .ReturnsAsync(new ValidationResult());

        var userRepoMock = new Mock<IConsumerRepository>();
        userRepoMock
            .Setup(r => r.FindByEmailAsync(dto.Email))
            .ReturnsAsync((ConsumerEntity)null);
        userRepoMock
            .Setup(r => r.CreateAsync(It.IsAny<ConsumerEntity>()))
            .ReturnsAsync(expectedUserId);

        var passwordHashserMock = new Mock<IPasswordHasher>();
        passwordHashserMock
            .Setup(h => h.HashPassword(dto.Password))
            .Returns(hashedPassword);

        ICreateConsumerUseCase useCase = new CreateConsumerUseCase(
        userRepoMock.Object,
        validatorMock.Object,
        passwordHashserMock.Object
        );
        //Act
        var result = await useCase.HandleAsync(dto, role);
        
        //Assert
        Assert.Equal(expectedUserId, result);
        validatorMock.Verify(v => v.ValidateAsync(dto, default), Times.Once);
        userRepoMock.Verify(r => r.FindByEmailAsync(dto.Email), Times.Once);
        passwordHashserMock.Verify(h => h.HashPassword(dto.Password), Times.Once);
        userRepoMock.Verify(r => r.CreateAsync(It.Is<ConsumerEntity>(u =>
            u.Name == dto.Name &&
            u.Email == dto.Email &&
            u.PasswordHash == hashedPassword &&
            u.UserRole == Role.Consumer
        )),  Times.Once);
    }

    [Fact]
    public async Task HadnleAsync_ShouldThrowValidationExcpetion_WhenEmailIsInvalid()
    {
        var userDto = new CreateConsumerDto
        {
            Name = "Samuel",
            Email = "email",
            Password = "123456",
            ConfirmedPassword = "123456"
        };

        var role = Role.Caregiver.ToString();
        
        var validationFailure = new FluentValidation.Results.ValidationFailure("Email", "Formato de email invalido");
        var validationMock = new Mock<IValidator<CreateConsumerDto>>();
        validationMock.Setup(v => v.ValidateAsync(userDto, default))
            .ReturnsAsync(new FluentValidation.Results.ValidationResult(new [] {validationFailure}));
        var userRepoMock = new Mock<IConsumerRepository>();
        var passwordHasherMock = new Mock<IPasswordHasher>();

        ICreateConsumerUseCase createConsumerUseCase = new CreateConsumerUseCase(
            userRepoMock.Object,
            validationMock.Object,
            passwordHasherMock.Object
        );
        
        await Assert.ThrowsAsync<ValidationException>(() => createConsumerUseCase.HandleAsync(userDto, role));
    }
     
}