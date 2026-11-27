using Velum.Application.UseCases.Patient.dto.GetAllPatients;

namespace Velum.Application.Interfaces.UseCases.Caregiver;

public interface IGetCaregiverPatientsUseCase
{
    Task<IReadOnlyList<GetAllPatientResponseDto>> GetPatientsAsync(Guid caregiverId);
}
