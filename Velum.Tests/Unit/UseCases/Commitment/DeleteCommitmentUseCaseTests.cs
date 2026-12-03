using FluentAssertions;
using Moq;
using Velum.Application.Functions.Errors;
using Velum.Application.UseCases.Commitment;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Tests.Unit.UseCases.Commitment;

public class DeleteCommitmentUseCaseTests
{
    private readonly Mock<ICommitmentRepository> _commitmentRepositoryMock = new();
    private readonly Mock<IPatientRepository> _patientRepositoryMock = new();

    private DeleteCommitmentUseCase CreateSut()
    {
        return new DeleteCommitmentUseCase(
            _commitmentRepositoryMock.Object,
            _patientRepositoryMock.Object
        );
    }

    [Fact]
    public async Task HandleAsync_ShouldDeleteCommitment_WhenUserIsOwnerConsumer()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente", consumerId, "Obs");
        var commitment = new CommitmentEntity(patient.Id, "Consulta", consumerId, DateTime.UtcNow.AddDays(1));

        _commitmentRepositoryMock
            .Setup(r => r.FindByIdAsync(commitment.Id))
            .ReturnsAsync(commitment);

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        _commitmentRepositoryMock
            .Setup(r => r.DeleteAsync(commitment))
            .Returns(Task.CompletedTask);

        var sut = CreateSut();

        // Act
        await sut.HandleAsync(commitment.Id, consumerId);

        // Assert
        _commitmentRepositoryMock.Verify(r => r.FindByIdAsync(commitment.Id), Times.Once);
        _patientRepositoryMock.Verify(r => r.FindByIdAsync(patient.Id), Times.Once);
        _commitmentRepositoryMock.Verify(r => r.DeleteAsync(commitment), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowCommitmentNotFound_WhenCommitmentDoesNotExist()
    {
        // Arrange
        var commitmentId = Guid.NewGuid();

        _commitmentRepositoryMock
            .Setup(r => r.FindByIdAsync(commitmentId))
            .ReturnsAsync((CommitmentEntity)null!);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(commitmentId, Guid.NewGuid());

        // Assert
        await act.Should().ThrowAsync<CommitmentNotFound>();
        _patientRepositoryMock.Verify(r => r.FindByIdAsync(It.IsAny<Guid>()), Times.Never);
        _commitmentRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<CommitmentEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowPatientNotFound_WhenPatientDoesNotExist()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var commitment = new CommitmentEntity(Guid.NewGuid(), "Consulta", consumerId, DateTime.UtcNow.AddDays(1));

        _commitmentRepositoryMock
            .Setup(r => r.FindByIdAsync(commitment.Id))
            .ReturnsAsync(commitment);

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(commitment.PatientId))
            .ReturnsAsync((PatientEntity)null!);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(commitment.Id, consumerId);

        // Assert
        await act.Should().ThrowAsync<PatientNotFound>();
        _commitmentRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<CommitmentEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowUserDontHavePermission_WhenUserIsNotTheOwner()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente", ownerId, "Obs");
        var commitment = new CommitmentEntity(patient.Id, "Consulta", ownerId, DateTime.UtcNow.AddDays(1));

        _commitmentRepositoryMock
            .Setup(r => r.FindByIdAsync(commitment.Id))
            .ReturnsAsync(commitment);

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(commitment.Id, otherUserId);

        // Assert
        await act.Should().ThrowAsync<UserDontHavePermission>();
        _commitmentRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<CommitmentEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowUserDontHavePermission_WhenUserIsAnAssignedCaregiver()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var caregiverId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente", consumerId, "Obs");
        var caregiver = new CaregiverEntity("Cuidador", "cuidador@test.com", consumerId, "hash", Role.Caregiver)
        {
            Id = caregiverId
        };
        patient.Caregivers.Add(caregiver);

        var commitment = new CommitmentEntity(patient.Id, "Consulta", caregiverId, DateTime.UtcNow.AddDays(1));

        _commitmentRepositoryMock
            .Setup(r => r.FindByIdAsync(commitment.Id))
            .ReturnsAsync(commitment);

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(commitment.Id, caregiverId);

        // Assert
        await act.Should().ThrowAsync<UserDontHavePermission>();
        _commitmentRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<CommitmentEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldPropagateException_WhenRepositoryFailsToDelete()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente", consumerId, "Obs");
        var commitment = new CommitmentEntity(patient.Id, "Consulta", consumerId, DateTime.UtcNow.AddDays(1));

        _commitmentRepositoryMock
            .Setup(r => r.FindByIdAsync(commitment.Id))
            .ReturnsAsync(commitment);

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        _commitmentRepositoryMock
            .Setup(r => r.DeleteAsync(commitment))
            .ThrowsAsync(new InvalidOperationException("Falha ao apagar"));

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(commitment.Id, consumerId);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("Falha ao apagar");
    }
}
