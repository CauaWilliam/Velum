using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces.UseCases.Users;
using Velum.Application.UseCase.Caregiver.dto.Get;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Application.UseCase.Caregiver;

public class GetAllCaregiverUseCase(
    IConsumerRepository _consumerRepository,
    ICaregiverRepository _caregiverRepository
    ) : IGetAllCaregiverUseCase
{
    public async Task<IReadOnlyList<GetAllCaregiverDto>> GetAllAsync(Guid consumerId, int pageNumber, int pageSize)
    {
        var consumer = await _consumerRepository.FindByIdAsync(consumerId);
        if (consumer is null) throw new UserNotFound();
        
        var caregiver = await _caregiverRepository.GetByConsumerIdAsync(consumerId,  pageNumber, pageSize);

        var result = caregiver.Select(c => new GetAllCaregiverDto
        {
            Id = c.Id ?? Guid.Empty,
            Name = c.Name,
            ConsumerId = consumer.Id ?? Guid.Empty,
            ConsumerName = consumer.Name,
        }).ToList();

        return result;
    }
}