using Velum.Application.UseCase.Patient.Create.dto;

namespace Velum.Application.Interfaces.UseCases.Patient;

public interface ICreatePatientUseCase
{
    Task<CreatePatientResponseDto> HandleAsync(CreatePatientDto data,  Guid  userId);
}