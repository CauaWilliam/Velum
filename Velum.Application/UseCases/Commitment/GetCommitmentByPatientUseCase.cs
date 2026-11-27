using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces.UseCases.Commitment;
using Velum.Application.UseCases.Commitment.dto;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Application.UseCases.Commitment;

public class GetCommitmentByPatientUseCase(
    ICommitmentRepository _commitmentRepository,
    IPatientRepository _patientRepository
    
):IGetCommitmentByPatientUseCase
{
    public async Task<IReadOnlyList<GetCommitmentResponseDto>> GetByPatientIdAsync(Guid patientId, Guid userId)
    {
        var patient = await _patientRepository.FindByIdAsync(patientId);
        if (patient is null) throw new PatientNotFound();
        
        patient.EnsureAcess(userId);
        
        var commitments = await _commitmentRepository.GetByPatientIdAsync(patientId);

        return commitments.Select(c => new GetCommitmentResponseDto
        {
            Id = c.Id,
            PatientId = c.PatientId,
            Name = c.Name,
            Time = c.Time,
            CreatedAt = c.CreatedAt,
            UpdatedAt = c.UpdatedAt
        }).ToList();
    }
}