using Velum.Application.UseCases.Commitment.dto.Create;

namespace Velum.Application.Interfaces.UseCases.Commitment;

public interface ICreateCommitmentUseCase
{
    Task<CreateCommitmentResponseDto> HandleAsync(CreateCommitmentDto data, Guid userId);
}
