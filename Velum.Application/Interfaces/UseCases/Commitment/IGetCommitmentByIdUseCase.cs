using Velum.Application.UseCases.Commitment.dto;

namespace Velum.Application.Interfaces.UseCases.Commitment;

public interface IGetCommitmentByIdUseCase
{
    Task<GetCommitmentResponseDto> GetByIdAsync(Guid id, Guid userId);
}