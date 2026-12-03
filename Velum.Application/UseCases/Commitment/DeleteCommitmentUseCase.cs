using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces.UseCases.Commitment;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Application.UseCases.Commitment;

public class DeleteCommitmentUseCase(
    ICommitmentRepository _commitmentRepository,
    IPatientRepository _patientRepository
) : IDeleteCommitmentUseCase
{
    public async Task HandleAsync(Guid commitmentId, Guid userId)
    {
        var commitment = await _commitmentRepository.FindByIdAsync(commitmentId);
        if (commitment is null) throw new CommitmentNotFound();

        var patient = await _patientRepository.FindByIdAsync(commitment.PatientId);
        if (patient is null) throw new PatientNotFound();

        if (patient.ConsumerId != userId) throw new UserDontHavePermission();

        await _commitmentRepository.DeleteAsync(commitment);
    }
}
