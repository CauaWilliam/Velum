using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces.UseCases.Medication;
using Velum.Application.UseCases.Medication.dto.Get;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Application.UseCases.Medication;

public class GetMedicationByIdUseCase(
    IMedicationRepository _medicationRepository,
    IPatientRepository _patientRepository
) : IGetMedicationByIdUseCase
{
    public async Task<GetMedicationResponseDto> GetByIdAsync(Guid medicationId, Guid userId)
    {
        var medication = await _medicationRepository.FindByIdAsync(medicationId);
        if (medication is null) throw new MedicationNotFound();
        
        var patient = await _patientRepository.FindByIdAsync(medication.PatientId);
        if (patient is null) throw new PatientNotFound();

        patient.EnsureAcess(userId);

        return new GetMedicationResponseDto
        {
            Id = medication.Id,
            PatientId = medication.PatientId,
            Name = medication.Name,
            Dosage = medication.Dosage,
            CreateByUserId = medication.CreateByUserId,
            CreatedAt = medication.CreatedAt,
            UpdatedAt = medication.UpdatedAt
        };
    }
}
