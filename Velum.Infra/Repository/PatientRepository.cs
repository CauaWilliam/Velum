using Microsoft.EntityFrameworkCore;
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

    public async Task AddCaregiverAsync(PatientEntity patient, CaregiverEntity caregiver)
    {
        patient.Caregivers.Add(caregiver);
        await _dbContext.SaveChangesAsync(); 
    }

    public async Task RemoveCaregiverAsync(Guid patientId, Guid caregiverId)
    {
        var patient = await _dbContext.Patients
            .Include(p => p.Caregivers)
            .FirstOrDefaultAsync(p => p.Id == patientId);
            
        var caregiver = await _dbContext.Caregivers.FindAsync(caregiverId);
        
        if (patient != null && caregiver != null)
        {
            patient.Caregivers.Remove(caregiver);
            await _dbContext.SaveChangesAsync();
        }
    }

    public async Task<PatientEntity?> FindByIdAsync(Guid patientId)
    {
        return await _dbContext.Patients
            .Include(p => p.Caregivers)
            .FirstOrDefaultAsync(p => p.Id == patientId);
    }

    public async Task<PatientEntity?> FindByIdWithDetailsAsync(Guid patientId)
    {
        return await _dbContext.Patients
            .AsNoTracking()
            .Include(p => p.Caregivers)
            .Include(p => p.Medications)
            .Include(p => p.Commitments)
            .FirstOrDefaultAsync(p => p.Id == patientId);
    }

    public async Task<IReadOnlyList<PatientEntity>> GetByConsumerIdAsync(Guid consumerId)
    {
        return await _dbContext.Patients
            .AsNoTracking()
            .Include(p => p.Caregivers)
            .Include(p => p.Medications)
            .Include(p => p.Commitments)
            .Where(p => p.ConsumerId == consumerId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PatientEntity>> GetByCaregiverIdAsync(Guid caregiverId)
    {
        return await _dbContext.Patients
            .AsNoTracking()
            .Include(p => p.Caregivers)
            .Include(p => p.Medications)
            .Include(p => p.Commitments)
            .Where(p => p.Caregivers.Any(c => c.Id == caregiverId))
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> ConsumerIdIsValid(Guid consumerId)
    {
        var patient = await _dbContext.Patients.AnyAsync(p => p.ConsumerId == consumerId);
        var caregiver = await _dbContext.Caregivers.AnyAsync(c => c.ConsumerId == consumerId);
        
        if (!patient || !caregiver)
        {
            return false;
        }
        
        return true;
    }
}
