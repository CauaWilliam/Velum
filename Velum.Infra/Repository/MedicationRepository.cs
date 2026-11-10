using Microsoft.EntityFrameworkCore;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;
using Velum.Infra.DataBase;

namespace Velum.Infra.Repository;

public class MedicationRepository(AppDbContext dbContext) : IMedicationRepository
{
    public async Task<MedicationEntity> CreateAsync(MedicationEntity medication)
    {
        var result = await dbContext.Medications.AddAsync(medication);
        await dbContext.SaveChangesAsync();
        return result.Entity;
    }

    public async Task<MedicationEntity?> FindByIdAsync(Guid id)
    {
        return await dbContext.Medications.FindAsync(id);
    }

    public async Task<IReadOnlyList<MedicationEntity>> GetByPatientIdAsync(Guid patientId)
    {
        return await dbContext.Medications
            .AsNoTracking()
            .Where(m => m.PatientId == patientId)
            .OrderBy(m => m.Name)
            .ToListAsync();
    }

    public async Task DeleteAsync(MedicationEntity medication)
    {
        dbContext.Medications.Remove(medication);
        await dbContext.SaveChangesAsync();
    }
}
