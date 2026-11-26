using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces.UseCases.Caregiver;
using Velum.Application.UseCase.Caregiver.dto.Get;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Application.UseCase.Caregiver;

public class GetCaregiverByIdUseCase(
    ICaregiverRepository _caregiverRepository,
    IConsumerRepository _consumerRepository
) : IGetCaregiverByIdUseCase
{
    public async Task<GetCaregiverResponseDto> GetByIdAsync(Guid caregiverId, Guid userId)
    {
        var caregiver = await _caregiverRepository.FindByIdAsync(caregiverId);
        if (caregiver is null)
        {
            throw new UserNotFound();
        }

        var isOwnerConsumer = caregiver.ConsumerId == userId;
        var isSelf = caregiver.Id == userId;

        if (!isOwnerConsumer && !isSelf)
        {
            throw new UserDontHavePermission();
        }

        var consumer = await _consumerRepository.FindByIdAsync(caregiver.ConsumerId);

        return new GetCaregiverResponseDto
        {
            Id = caregiver.Id ?? Guid.Empty,
            Name = caregiver.Name,
            Email = caregiver.Email,
            ConsumerId = caregiver.ConsumerId,
            ConsumerName = consumer?.Name,
            CreatedAt = caregiver.CreatedAt
        };
    }
}
