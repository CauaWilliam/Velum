using Velum.Application.UseCase.Patient.dto;
using Velum.Domain.Entities;

namespace Velum.Application.Interfaces.UseCases.Patient;

public interface ICreatePatientUseCase
{
    Task<CreatePatientResponseDto> HandleAsync(CreatePatientDto data,  Guid  userId);
}