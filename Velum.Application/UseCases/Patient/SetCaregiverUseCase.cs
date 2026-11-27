using FluentValidation;
using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces.UseCases.Patient;
using Velum.Application.UseCases.Patient.dto.SetCaregiver;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Application.UseCases.Patient;

public class SetCaregiverUseCase(
    IValidator<SetCaregiverDto> _validator,
    IPatientRepository _patientRepository,
    ICaregiverRepository  _caregiverRepository
    
    ): ISetCaregiverUseCase
{
    public async Task<SetCaregiverResponseDto> HandleAsync(SetCaregiverDto data, Guid  consumerId)
    {
        var validateResult = await _validator.ValidateAsync(data);
        if (!validateResult.IsValid) throw new ValidationException(validateResult.Errors);
        
        var patient = await _patientRepository.FindByIdAsync(data.PatientId);
        var caregiver = await _caregiverRepository.GetByIdAsync(data.CaregiverId);

        if (patient == null || caregiver == null) throw new UserNotFound();

        // O paciente e o cuidador precisam pertencer ao consumer autenticado
        if (patient.ConsumerId != consumerId) throw new UserDontHavePermission();
        if (caregiver.ConsumerId != consumerId) throw new UserDontHavePermission();

        if (patient.Caregivers.Any(c => c.Id == caregiver.Id)) throw new Exception("Cuidador ja associado ao paciente");
        
        await _patientRepository.AddCaregiverAsync(patient, caregiver);

        return new SetCaregiverResponseDto
        {
            CaregiverId = caregiver.Id ?? Guid.Empty,
            CaregiverName = caregiver.Name,
            PatientId = patient.Id,
            PatientName = patient.Name
        };
    }
}
