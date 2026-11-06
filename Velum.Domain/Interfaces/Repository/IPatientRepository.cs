using Velum.Domain.Entities;

namespace Velum.Domain.Interfaces.Repository;

public interface IPatientRepository
{
    Task<PatientEntity> CreateAsync(PatientEntity  patient); 
    Task AddCaregiverAsync(PatientEntity patient, CaregiverEntity caregiver);
    Task RemoveCaregiverAsync(Guid patientId, Guid caregiverId);
    Task<PatientEntity> FindByIdAsync(Guid patientId);
}