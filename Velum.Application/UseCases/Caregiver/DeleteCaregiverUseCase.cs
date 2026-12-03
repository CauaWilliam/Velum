using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces.UseCases.Caregiver;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Application.UseCase.Caregiver;

public class DeleteCaregiverUseCase(
    ICaregiverRepository _caregiverRepository
) : IDeleteCaregiverUseCase
{
    public async Task HandleAsync(Guid caregiverId, Guid userId)
    {
        var caregiver = await _caregiverRepository.FindByIdAsync(caregiverId);
        if (caregiver is null) throw new UserNotFound();

        if (caregiver.ConsumerId != userId) throw new UserDontHavePermission();

        await _caregiverRepository.DeleteAsync(caregiver);
    }
}
