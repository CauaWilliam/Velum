using FluentValidation;

namespace Velum.Application.UseCases.Medication.dto.Create;

public class CreateMedicationDtoValidator : AbstractValidator<CreateMedicationDto>
{
    public CreateMedicationDtoValidator()
    {
        RuleFor(x => x.PatientId)
            .NotEmpty().WithMessage("O ID do paciente é obrigatório");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("O nome do medicamento é obrigatório")
            .MaximumLength(100).WithMessage("O nome não pode exceder 100 caracteres");

        RuleFor(x => x.Dosage)
            .GreaterThan(0).WithMessage("A dosagem deve ser maior que zero");
    }
}
