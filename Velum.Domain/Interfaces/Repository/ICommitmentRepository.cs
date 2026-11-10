using Velum.Domain.Entities;

namespace Velum.Domain.Interfaces.Repository;

public interface ICommitmentRepository
{
    Task<CommitmentEntity> CreateAsync(CommitmentEntity commitment);
    Task<CommitmentEntity?> FindByIdAsync(Guid id);
    Task<IReadOnlyList<CommitmentEntity>> GetByPatientIdAsync(Guid patientId);
    Task DeleteAsync(CommitmentEntity commitment);
}
