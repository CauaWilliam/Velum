using FluentValidation;

namespace Velum.Application.UseCase.Caregiver.dto.Create;

public class CreateCaregiverDtoValidator : AbstractValidator<CreateCaregiverDto>
{
    public CreateCaregiverDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("O nome é obrigatorio")
            .MaximumLength(50);
        
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("O email é obrigatorio")
            .EmailAddress().WithMessage("O email informado não é valido");
        
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("A senha é obrigatória.")
            .MinimumLength(6).WithMessage("A senha deve ter no mínimo 6 caracteres.");
        
        RuleFor(x => x.ConfirmedPassword)
            .NotEmpty().WithMessage("Por favor confirme a sua senha.")
            .Equal(x => x.Password).WithMessage("As senhas informadas não coincidem.");
    }
}