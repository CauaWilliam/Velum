using FluentValidation;

namespace Velum.Application.UseCases.Commitment.dto.Create;

public class CreateCommitmentDtoValidator : AbstractValidator<CreateCommitmentDto>
{
    public CreateCommitmentDtoValidator()
    {
        RuleFor(x => x.PatientId)
            .NotEmpty().WithMessage("O ID do paciente é obrigatório");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("O nome do compromisso é obrigatório")
            .MaximumLength(100).WithMessage("O nome não pode exceder 100 caracteres");

        RuleFor(x => x.Time)
            .NotEmpty().WithMessage("O horário do compromisso é obrigatório");
    }
}
