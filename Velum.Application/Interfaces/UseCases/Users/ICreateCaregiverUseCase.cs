using Velum.Application.UseCase.Caregiver.dto.Create;

namespace Velum.Application.Interfaces.UseCases.Users;

public interface ICreateCaregiverUseCase
{
    Task<Guid> HandleAsync(CreateCaregiverDto data, string role, Guid userId);
}