using FluentValidation.TestHelper;
using Velum.Application.UseCase.Auth.Login.dto;

namespace Velum.Tests.Unit.Validators;

public class LoginDtoValidatorTests
{
    private readonly LoginDtoValidator _validator = new();

    [Fact]
    public void ShouldNotHaveErrors_WhenDtoIsValid()
    {
        // Arrange
        var dto = new LoginDto { Email = "user@example.com", Password = "Password123" };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ShouldHaveError_WhenEmailIsNullOrEmpty(string? email)
    {
        // Arrange
        var dto = new LoginDto { Email = email!, Password = "Password123" };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Email)
            .WithErrorMessage("Insira um endereço de email");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ShouldHaveError_WhenPasswordIsNullOrEmpty(string? password)
    {
        // Arrange
        var dto = new LoginDto { Email = "user@example.com", Password = password! };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Password)
            .WithErrorMessage("Insira uma senha");
    }
}
