using FluentAssertions;
using Velum.Application.UseCases.Auth.Logout.dto;

namespace Velum.Tests.Unit.Validators;

public class LogoutDtoValidatorTests
{
    private readonly LogoutDtoValidator _validator = new();

    [Fact]
    public void Validate_ShouldPass_WhenRefreshTokenIsValid()
    {
        var dto = new LogoutDto { RefreshToken = "valid_refresh_token" };
        var result = _validator.Validate(dto);
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void Validate_ShouldFail_WhenRefreshTokenIsEmpty(string? invalidToken)
    {
        var dto = new LogoutDto { RefreshToken = invalidToken! };
        var result = _validator.Validate(dto);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "RefreshToken");
    }
}
