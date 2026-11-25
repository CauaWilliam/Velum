using Velum.Application.UseCases.Patient.dto.SetCaregiver;

namespace Velum.Application.Interfaces.UseCases.Patient;

public interface ISetCaregiverUseCase
{
    public Task<SetCaregiverResponseDto> HandleAsync(SetCaregiverDto data, Guid consumerId);
}