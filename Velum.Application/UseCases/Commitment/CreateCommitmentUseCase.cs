using FluentValidation;
using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces.UseCases.Commitment;
using Velum.Application.UseCases.Commitment.dto.Create;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Application.UseCases.Commitment;

public class CreateCommitmentUseCase(
    IValidator<CreateCommitmentDto> _validator,
    IPatientRepository _patientRepository,
    ICommitmentRepository _commitmentRepository
) : ICreateCommitmentUseCase
{
    public async Task<CreateCommitmentResponseDto> HandleAsync(CreateCommitmentDto data, Guid userId)
    {
        var validationResult = await _validator.ValidateAsync(data);
        if (!validationResult.IsValid) throw new ValidationException(validationResult.Errors);

        var patient = await _patientRepository.FindByIdAsync(data.PatientId);
        if (patient == null) throw new PatientNotFound();

        var isOwner = patient.ConsumerId == userId;
        var isAssignedCaregiver = patient.Caregivers.Any(c => c.Id == userId);

        if (!isOwner && !isAssignedCaregiver)
        {
            throw new UserDontHavePermission();
        }

        var commitment = new CommitmentEntity(patient.Id, data.Name, userId, data.Time);
        var created = await _commitmentRepository.CreateAsync(commitment);

        return new CreateCommitmentResponseDto
        {
            Id = created.Id,
            PatientId = created.PatientId,
            Name = created.Name,
            Time = created.Time,
            CreatedAt = created.CreatedAt
        };
    }
}
