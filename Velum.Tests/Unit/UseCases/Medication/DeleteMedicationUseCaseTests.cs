using FluentAssertions;
using Moq;
using Velum.Application.Functions.Errors;
using Velum.Application.UseCases.Medication;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Tests.Unit.UseCases.Medication;

public class DeleteMedicationUseCaseTests
{
    private readonly Mock<IMedicationRepository> _medicationRepositoryMock = new();
    private readonly Mock<IPatientRepository> _patientRepositoryMock = new();

    private DeleteMedicationUseCase CreateSut()
    {
        return new DeleteMedicationUseCase(
            _medicationRepositoryMock.Object,
            _patientRepositoryMock.Object
        );
    }

    [Fact]
    public async Task HandleAsync_ShouldDeleteMedication_WhenUserIsOwnerConsumer()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente", consumerId, "Obs");
        var medication = new MedicationEntity(patient.Id, "Dipirona", consumerId, 500m);

        _medicationRepositoryMock
            .Setup(r => r.FindByIdAsync(medication.Id))
            .ReturnsAsync(medication);

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        _medicationRepositoryMock
            .Setup(r => r.DeleteAsync(medication))
            .Returns(Task.CompletedTask);

        var sut = CreateSut();

        // Act
        await sut.HandleAsync(medication.Id, consumerId);

        // Assert
        _medicationRepositoryMock.Verify(r => r.FindByIdAsync(medication.Id), Times.Once);
        _patientRepositoryMock.Verify(r => r.FindByIdAsync(patient.Id), Times.Once);
        _medicationRepositoryMock.Verify(r => r.DeleteAsync(medication), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowMedicationNotFound_WhenMedicationDoesNotExist()
    {
        // Arrange
        var medicationId = Guid.NewGuid();

        _medicationRepositoryMock
            .Setup(r => r.FindByIdAsync(medicationId))
            .ReturnsAsync((MedicationEntity)null!);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(medicationId, Guid.NewGuid());

        // Assert
        await act.Should().ThrowAsync<MedicationNotFound>();
        _patientRepositoryMock.Verify(r => r.FindByIdAsync(It.IsAny<Guid>()), Times.Never);
        _medicationRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<MedicationEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowPatientNotFound_WhenPatientDoesNotExist()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var medication = new MedicationEntity(Guid.NewGuid(), "Dipirona", consumerId, 500m);

        _medicationRepositoryMock
            .Setup(r => r.FindByIdAsync(medication.Id))
            .ReturnsAsync(medication);

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(medication.PatientId))
            .ReturnsAsync((PatientEntity)null!);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(medication.Id, consumerId);

        // Assert
        await act.Should().ThrowAsync<PatientNotFound>();
        _medicationRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<MedicationEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowUserDontHavePermission_WhenUserIsNotTheOwner()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente", ownerId, "Obs");
        var medication = new MedicationEntity(patient.Id, "Dipirona", ownerId, 500m);

        _medicationRepositoryMock
            .Setup(r => r.FindByIdAsync(medication.Id))
            .ReturnsAsync(medication);

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(medication.Id, otherUserId);

        // Assert
        await act.Should().ThrowAsync<UserDontHavePermission>();
        _medicationRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<MedicationEntity>()), Times.Never);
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

        var medication = new MedicationEntity(patient.Id, "Ibuprofeno", caregiverId, 400m);

        _medicationRepositoryMock
            .Setup(r => r.FindByIdAsync(medication.Id))
            .ReturnsAsync(medication);

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(medication.Id, caregiverId);

        // Assert
        await act.Should().ThrowAsync<UserDontHavePermission>();
        _medicationRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<MedicationEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldPropagateException_WhenRepositoryFailsToDelete()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente", consumerId, "Obs");
        var medication = new MedicationEntity(patient.Id, "Dipirona", consumerId, 500m);

        _medicationRepositoryMock
            .Setup(r => r.FindByIdAsync(medication.Id))
            .ReturnsAsync(medication);

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        _medicationRepositoryMock
            .Setup(r => r.DeleteAsync(medication))
            .ThrowsAsync(new InvalidOperationException("Falha ao apagar"));

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(medication.Id, consumerId);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("Falha ao apagar");
    }
}
