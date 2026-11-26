using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces.UseCases.Patient;
using Velum.Application.UseCases.Patient.dto.GetAllPatients;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Application.UseCases.Patient;

public class GetPatientByIdUseCase(
    IPatientRepository _patientRepository
) : IGetPatientByIdUseCase
{
    public async Task<GetPatientResponseDto> GetByIdAsync(Guid patientId, Guid userId)
    {
        var patient = await _patientRepository.FindByIdWithDetailsAsync(patientId);
        if (patient == null)
        {
            throw new PatientNotFound();
        }

        var isOwner = patient.ConsumerId == userId;
        var isAssignedCaregiver = patient.Caregivers.Any(c => c.Id == userId);

        if (!isOwner && !isAssignedCaregiver)
        {
            throw new UserDontHavePermission();
        }

        return new GetPatientResponseDto
        {
            Id = patient.Id,
            Name = patient.Name,
            Observations = patient.Observations,
            ConsumerId = patient.ConsumerId,
            Caregivers = patient.Caregivers.Select(c => new GetAllPatientCaregiversDto
            {
                Id = c.Id ?? Guid.Empty,
                Name = c.Name,
            }),
            Medications = patient.Medications.Select(m => new GetAllPatientMedicationDto
            {
                Id = m.Id,
                Name = m.Name,
                Dosage = m.Dosage,
            }),
            Commitments = patient.Commitments.Select(c => new GetAllPatientCommitmentDto
            {
                Id = c.Id,
                Name = c.Name,
                Time = c.Time,
            })
        };
    }
}
