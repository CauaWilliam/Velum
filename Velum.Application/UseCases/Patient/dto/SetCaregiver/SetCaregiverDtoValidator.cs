using FluentValidation;

namespace Velum.Application.UseCases.Patient.dto.SetCaregiver;

public class SetCaregiverDtoValidator : AbstractValidator<SetCaregiverDto>
{
    public SetCaregiverDtoValidator()
    {
        RuleFor(x => x.PatientId)
            .NotEmpty()
            .WithMessage("Please specify a patientId.");
        
        RuleFor(x => x.CaregiverId)
            .NotEmpty()
            .WithMessage("Please specify a caregiverId.");
    }
}