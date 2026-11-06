using FluentValidation;

namespace Velum.Application.UseCase.Auth.Login.dto;

public class LoginDtoValidator : AbstractValidator<LoginDto>
{
    public LoginDtoValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Insira um endereço de email");
        
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Insira uma senha");
    }
}