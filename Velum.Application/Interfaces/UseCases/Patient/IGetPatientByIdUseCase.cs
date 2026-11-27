using Velum.Application.UseCases.Patient.dto.GetAllPatients;

namespace Velum.Application.Interfaces.UseCases.Patient;

public interface IGetPatientByIdUseCase
{
    Task<GetPatientResponseDto> GetByIdAsync(Guid patientId, Guid userId);
}
