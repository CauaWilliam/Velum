using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces.UseCases.Caregiver;
using Velum.Application.UseCases.Patient.dto.GetAllPatients;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Application.UseCase.Caregiver;

public class GetCaregiverPatientsUseCase(
    ICaregiverRepository _caregiverRepository,
    IPatientRepository _patientRepository
) : IGetCaregiverPatientsUseCase
{
    public async Task<IReadOnlyList<GetAllPatientResponseDto>> GetPatientsAsync(Guid caregiverId)
    {
        var caregiver = await _caregiverRepository.FindByIdAsync(caregiverId);
        if (caregiver is null)
        {
            throw new UserNotFound();
        }

        var patients = await _patientRepository.GetByCaregiverIdAsync(caregiverId);

        var result = patients.Select(p => new GetAllPatientResponseDto
        {
            Id = p.Id,
            Name = p.Name,
            Observations = p.Observations,
            ConsumerId = p.ConsumerId,
            Caregivers = p.Caregivers.Select(c => new GetAllPatientCaregiversDto
            {
                Id = c.Id ?? Guid.Empty,
                Name = c.Name,
            }),
            Medications = p.Medications.Select(m => new GetAllPatientMedicationDto
            {
                Id = m.Id,
                Name = m.Name,
                Dosage = m.Dosage,
            }),
            Commitments = p.Commitments.Select(c => new GetAllPatientCommitmentDto
            {
                Id = c.Id,
                Name = c.Name,
                Time = c.Time,
            })
        }).ToList();

        return result;
    }
}
