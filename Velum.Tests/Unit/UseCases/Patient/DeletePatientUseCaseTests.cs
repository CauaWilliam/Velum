using FluentAssertions;
using Moq;
using Velum.Application.Functions.Errors;
using Velum.Application.UseCases.Patient;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Tests.Unit.UseCases.Patient;

public class DeletePatientUseCaseTests
{
    private readonly Mock<IPatientRepository> _patientRepositoryMock = new();

    private DeletePatientUseCase CreateSut()
    {
        return new DeletePatientUseCase(_patientRepositoryMock.Object);
    }

    [Fact]
    public async Task HandleAsync_ShouldDeletePatient_WhenUserIsOwnerConsumer()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente", consumerId, "Obs");

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        _patientRepositoryMock
            .Setup(r => r.DeleteAsync(patient))
            .Returns(Task.CompletedTask);

        var sut = CreateSut();

        // Act
        await sut.HandleAsync(patient.Id, consumerId);

        // Assert
        _patientRepositoryMock.Verify(r => r.FindByIdAsync(patient.Id), Times.Once);
        _patientRepositoryMock.Verify(r => r.DeleteAsync(patient), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowPatientNotFound_WhenPatientDoesNotExist()
    {
        // Arrange
        var patientId = Guid.NewGuid();

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patientId))
            .ReturnsAsync((PatientEntity)null!);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(patientId, Guid.NewGuid());

        // Assert
        await act.Should().ThrowAsync<PatientNotFound>();
        _patientRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<PatientEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowUserDontHavePermission_WhenUserIsNotTheOwner()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente", ownerId, "Obs");

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(patient.Id, otherUserId);

        // Assert
        await act.Should().ThrowAsync<UserDontHavePermission>();
        _patientRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<PatientEntity>()), Times.Never);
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

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(patient.Id, caregiverId);

        // Assert
        await act.Should().ThrowAsync<UserDontHavePermission>();
        _patientRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<PatientEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldPropagateException_WhenRepositoryFailsToDelete()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente", consumerId, "Obs");

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        _patientRepositoryMock
            .Setup(r => r.DeleteAsync(patient))
            .ThrowsAsync(new InvalidOperationException("Falha ao apagar"));

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(patient.Id, consumerId);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("Falha ao apagar");
    }
}
