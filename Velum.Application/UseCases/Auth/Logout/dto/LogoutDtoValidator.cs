using FluentValidation;

namespace Velum.Application.UseCases.Auth.Logout.dto;

public class LogoutDtoValidator : AbstractValidator<LogoutDto>
{
    public LogoutDtoValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty().WithMessage("O refresh token é obrigatório");
    }
}
