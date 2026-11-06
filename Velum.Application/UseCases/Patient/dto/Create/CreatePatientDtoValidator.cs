using FluentValidation;

namespace Velum.Application.UseCase.Patient.Create.dto;

public class CreatePatientDtoValidator : AbstractValidator<CreatePatientDto>
{
    public CreatePatientDtoValidator()
    {
        RuleFor(p => p.Name)
            .NotEmpty()
            .WithMessage("Name is required")
            .MaximumLength(200);
        
    }
}