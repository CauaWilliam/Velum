using FluentValidation;
using Velum.Application.Interfaces.UseCases.Patient;
using Velum.Application.UseCase.Patient.dto;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Application.UseCase.Patient;

public class CreateCreatePatientUseCase(
IValidator<CreatePatientDto> _validator,
IConsumerRepository _consumerRepository,
IPatientRepository _patientRepository
) 
: ICreatePatientUseCase
{
    public async Task<CreatePatientResponseDto> HandleAsync(CreatePatientDto data, Guid  consumerId)
    {
        var validateResult = await _validator.ValidateAsync(data);
        if (!validateResult.IsValid) throw new ValidationException(validateResult.Errors);

        var consumerExist = await _consumerRepository.FindByIdAsync(consumerId);
        if (consumerExist is null) throw new UnauthorizedAccessException();

        PatientEntity patient = new PatientEntity(data.Name, consumerId, data.Observations);
        
        await _patientRepository.CreateAsync(patient);

        return new CreatePatientResponseDto()
        {
            Id = patient.Id,
            Name = patient.Name,
            Observation = patient.Observations,
            ConsumerId = patient.ConsumerId
        };
    }
}