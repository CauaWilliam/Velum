using Velum.Application.Interfaces.UseCases.Patient;
using Velum.Application.UseCases.Patient.dto.GetAllPatients;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Application.UseCases.Patient;

public class GetAllPatientUseCase(
    IPatientRepository _patientRepository
    ) : IGetAllPatientUseCase
{
    public async Task<IReadOnlyList<GetAllPatientResponseDto>> GetAllAsync(Guid consumerId,  int pageNumber, int pageSize)
    {
        var validateAssing = await _patientRepository.ConsumerIdIsValid(consumerId);
        if (!validateAssing) throw new UnauthorizedAccessException();

        var patients = await _patientRepository.GetByConsumerIdAsync(consumerId, pageNumber, pageSize);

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