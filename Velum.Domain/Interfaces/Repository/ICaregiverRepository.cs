using Velum.Domain.Entities;

namespace Velum.Domain.Interfaces.Repository;

public interface ICaregiverRepository
{
    Task<CaregiverEntity> GetByIdAsync(Guid id);
    Task<Guid> CreateAsync(CaregiverEntity caregiver);
    Task<CaregiverEntity?> FindByIdAsync(Guid id);
    Task<CaregiverEntity?> FindByEmailAsync(string email);
    Task<IReadOnlyList<CaregiverEntity>> GetByConsumerIdAsync(Guid consumerId, int pageNumber, int pageSize);
    Task<bool> ConsumerIdIsValid(Guid consumerId);
}
