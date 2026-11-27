using Velum.Application.UseCase.Caregiver.dto.Get;

namespace Velum.Application.Interfaces.UseCases.Users;

public interface IGetAllCaregiverUseCase
{
    public Task<IReadOnlyList<GetAllCaregiverDto>> GetAllAsync(Guid consumerId,  int pageNumber, int pageSize);
}