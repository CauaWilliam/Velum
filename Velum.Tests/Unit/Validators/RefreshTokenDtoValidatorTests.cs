using FluentValidation.TestHelper;
using Velum.Application.UseCase.Auth.Refresh.dto;

namespace Velum.Tests.Unit.Validators;

public class RefreshTokenDtoValidatorTests
{
    private readonly RefreshTokenDtoValidator _validator = new();

    [Fact]
    public void ShouldNotHaveErrors_WhenDtoIsValid()
    {
        // Arrange
        var dto = new RefreshTokenDto { RefreshToken = "valid_refresh_token_string" };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void ShouldHaveError_WhenRefreshTokenIsNull()
    {
        // Arrange
        var dto = new RefreshTokenDto { RefreshToken = null! };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.RefreshToken)
            .WithErrorMessage("Refresh token is required");
    }
}
