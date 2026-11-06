using FluentValidation;

namespace Velum.Application.UseCase.Auth.Refresh.dto;

public class RefreshTokenDtoValidator : AbstractValidator<RefreshTokenDto>
{
    public RefreshTokenDtoValidator()
    {
        RuleFor(r => r.RefreshToken).NotNull().WithMessage("Refresh token is required");
    }
}