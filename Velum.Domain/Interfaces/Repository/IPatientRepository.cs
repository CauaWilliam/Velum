using Velum.Domain.Entities;

namespace Velum.Domain.Interfaces.Repository;

public interface IPatientRepository
{
    Task<PatientEntity> CreateAsync(PatientEntity data);
    Task AddCaregiverAsync(PatientEntity patient, CaregiverEntity caregiver);
    Task RemoveCaregiverAsync(Guid patientId, Guid caregiverId);
    Task<PatientEntity?> FindByIdAsync(Guid patientId);
    Task<PatientEntity?> FindByIdWithDetailsAsync(Guid patientId);
    Task<IReadOnlyList<PatientEntity>> GetByConsumerIdAsync(Guid consumerId,  int pageNumber, int pageSize);
    Task<IReadOnlyList<PatientEntity>> GetByCaregiverIdAsync(Guid caregiverId);
    Task<bool> ConsumerIdIsValid(Guid consumerId);
}
