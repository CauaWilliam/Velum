using Velum.Domain.Entities;

namespace Velum.Domain.Interfaces.Repository;

public interface IMedicationRepository
{
    Task<MedicationEntity> CreateAsync(MedicationEntity medication);
    Task<MedicationEntity?> FindByIdAsync(Guid id);
    Task<IReadOnlyList<MedicationEntity>> GetByPatientIdAsync(Guid patientId);
    Task DeleteAsync(MedicationEntity medication);
}
