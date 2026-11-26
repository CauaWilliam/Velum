using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces.UseCases.Commitment;
using Velum.Application.UseCases.Commitment.dto;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Application.UseCases.Commitment;

public class GetCommitmentByIdUseCase(
    ICommitmentRepository _commitmentRepository,
    IPatientRepository _patientRepository
): IGetCommitmentByIdUseCase
{
    public async Task<GetCommitmentResponseDto> GetByIdAsync(Guid id, Guid userId)
    {
        var commitment = await _commitmentRepository.FindByIdAsync(id);
        if (commitment is null) throw new CommitmentNotFound();

        var patient = await _patientRepository.FindByIdAsync(commitment.PatientId);
        if(patient is null) throw new PatientNotFound();
        
        patient.EnsureAcess(userId);

        return new GetCommitmentResponseDto
        {
            Id = commitment.Id,
            Name = commitment.Name,
            PatientId = patient.Id,
            Time = commitment.Time,
            CreatedAt = commitment.CreatedAt,
            UpdatedAt = commitment.UpdatedAt,
        };
    }
}