using Velum.Application.UseCase.Caregiver.dto.Get;

namespace Velum.Application.Interfaces.UseCases.Caregiver;

public interface IGetCaregiverByIdUseCase
{
    Task<GetCaregiverResponseDto> GetByIdAsync(Guid caregiverId, Guid userId);
}
