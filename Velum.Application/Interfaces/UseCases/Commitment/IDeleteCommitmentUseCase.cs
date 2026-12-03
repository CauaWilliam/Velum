namespace Velum.Application.Interfaces.UseCases.Commitment;

public interface IDeleteCommitmentUseCase
{
    Task HandleAsync(Guid commitmentId, Guid userId);
}
