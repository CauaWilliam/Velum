using Velum.Application.UseCases.Commitment.dto;

namespace Velum.Application.Interfaces.UseCases.Commitment;

public interface IGetCommitmentByPatientUseCase
{
    Task<IReadOnlyList<GetCommitmentResponseDto>> GetByPatientIdAsync(Guid patientId, Guid userId);
}