using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;
using Velum.Infra.DataBase;

namespace Velum.Infra.Repository;

public class PatientRepository(AppDbContext _dbContext) : IPatientRepository
{
    public async Task<PatientEntity> CreateAsync(PatientEntity data)
    {
        var result = await _dbContext.Patients.AddAsync(data);
        await _dbContext.SaveChangesAsync();
        return result.Entity;
    }
    
}