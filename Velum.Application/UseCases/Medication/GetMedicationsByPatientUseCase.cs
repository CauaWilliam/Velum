using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces.UseCases.Medication;
using Velum.Application.UseCases.Medication.dto.Get;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Application.UseCases.Medication;

public class GetMedicationsByPatientUseCase(
    IPatientRepository _patientRepository,
    IMedicationRepository _medicationRepository
) : IGetMedicationsByPatientUseCase
{
    public async Task<IReadOnlyList<GetMedicationResponseDto>> GetByPatientIdAsync(Guid patientId, Guid userId)
    {
        var patient = await _patientRepository.FindByIdAsync(patientId);
        if (patient is null)
        {
            throw new PatientNotFound();
        }
        
        patient.EnsureAcess(userId);
        
        var medications = await _medicationRepository.GetByPatientIdAsync(patientId);

        return medications.Select(m => new GetMedicationResponseDto
        {
            Id = m.Id,
            PatientId = m.PatientId,
            Name = m.Name,
            Dosage = m.Dosage,
            CreateByUserId = m.CreateByUserId,
            CreatedAt = m.CreatedAt,
            UpdatedAt = m.UpdatedAt
        }).ToList();
    }
}
