using Velum.Domain.Entities;

namespace Velum.Domain.Interfaces.Repository;

public interface IPatientRepository
{
    Task<PatientEntity> CreateAsync(PatientEntity  patient); 
}