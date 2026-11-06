using Microsoft.EntityFrameworkCore;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;
using Velum.Infra.DataBase;
using Velum.Infra.Functions.Errors;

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
        var patient = await _dbContext.Patients.FindAsync(patientId);
        var caregiver = await _dbContext.Caregivers.FindAsync(caregiverId);
        
        patient.Caregivers.Remove(caregiver);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<PatientEntity> FindByIdAsync(Guid patientId)
    {
        return await _dbContext.Patients.FindAsync(patientId);
    }
}