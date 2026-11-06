using FluentValidation.TestHelper;
using Velum.Application.UseCase.Consumer.dto.create;

namespace Velum.Tests.Unit.Validators;

public class CreateConsumerDtoValidatorTests
{
    private readonly CreateConsumerDtoValidator _validator = new();

    private static CreateConsumerDto CreateValidDto() => new()
    {
        Name = "Valid Consumer",
        Email = "consumer@example.com",
        Password = "Password123!",
        ConfirmedPassword = "Password123!"
    };

    [Fact]
    public void ShouldNotHaveErrors_WhenDtoIsValid()
    {
        // Arrange
        var dto = CreateValidDto();

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ShouldHaveError_WhenNameIsEmpty(string? invalidName)
    {
        // Arrange
        var dto = CreateValidDto();
        dto.Name = invalidName!;

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Name)
            .WithErrorMessage("O nome é obrigatorio");
    }

    [Fact]
    public void ShouldHaveError_WhenNameExceeds50Characters()
    {
        // Arrange
        var dto = CreateValidDto();
        dto.Name = new string('a', 51);

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ShouldHaveError_WhenEmailIsEmpty(string? invalidEmail)
    {
        // Arrange
        var dto = CreateValidDto();
        dto.Email = invalidEmail!;

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Email)
            .WithErrorMessage("O email é obrigatorio");
    }

    [Theory]
    [InlineData("invalid-email")]
    [InlineData("test@")]
    [InlineData("@domain.com")]
    public void ShouldHaveError_WhenEmailFormatIsInvalid(string invalidEmail)
    {
        // Arrange
        var dto = CreateValidDto();
        dto.Email = invalidEmail;

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Email)
            .WithErrorMessage("O email informado não é valido");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void ShouldHaveError_WhenPasswordIsEmpty(string? invalidPassword)
    {
        // Arrange
        var dto = CreateValidDto();
        dto.Password = invalidPassword!;
        dto.ConfirmedPassword = invalidPassword!;

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Password)
            .WithErrorMessage("A senha é obrigatória.");
    }

    [Fact]
    public void ShouldHaveError_WhenPasswordIsShorterThan6Characters()
    {
        // Arrange
        var dto = CreateValidDto();
        dto.Password = "12345";
        dto.ConfirmedPassword = "12345";

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Password)
            .WithErrorMessage("A senha deve ter no mínimo 6 caracteres.");
    }

    [Fact]
    public void ShouldHaveError_WhenConfirmedPasswordDoesNotMatchPassword()
    {
        // Arrange
        var dto = CreateValidDto();
        dto.ConfirmedPassword = "DifferentPassword123!";

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.ConfirmedPassword)
            .WithErrorMessage("As senhas informadas não coincidem.");
    }
}
