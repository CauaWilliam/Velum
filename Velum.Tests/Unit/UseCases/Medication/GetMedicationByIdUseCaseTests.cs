using FluentAssertions;
using Moq;
using Velum.Application.Functions.Errors;
using Velum.Application.UseCases.Medication;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Tests.Unit.UseCases.Medication;

public class GetMedicationByIdUseCaseTests
{
    private readonly Mock<IMedicationRepository> _medicationRepositoryMock = new();
    private readonly Mock<IPatientRepository> _patientRepositoryMock = new();

    private GetMedicationByIdUseCase CreateSut()
    {
        return new GetMedicationByIdUseCase(
            _medicationRepositoryMock.Object,
            _patientRepositoryMock.Object
        );
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnMedication_WhenUserIsOwnerConsumer()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente Teste", consumerId, "Obs");
        var medication = new MedicationEntity(patient.Id, "Dipirona", consumerId, 500m);

        _medicationRepositoryMock
            .Setup(r => r.FindByIdAsync(medication.Id))
            .ReturnsAsync(medication);

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        var sut = CreateSut();

        // Act
        var result = await sut.GetByIdAsync(medication.Id, consumerId);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(medication.Id);
        result.PatientId.Should().Be(patient.Id);
        result.Name.Should().Be("Dipirona");
        result.Dosage.Should().Be(500m);

        _medicationRepositoryMock.Verify(r => r.FindByIdAsync(medication.Id), Times.Once);
        _patientRepositoryMock.Verify(r => r.FindByIdAsync(patient.Id), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnMedication_WhenUserIsAssignedCaregiver()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var caregiverId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente Teste", consumerId, "Obs");
        var caregiver = new CaregiverEntity("Cuidador", "caregiver@test.com", consumerId, "hash", Role.Caregiver)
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
        var result = await sut.GetByIdAsync(medication.Id, caregiverId);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(medication.Id);
        result.Name.Should().Be("Ibuprofeno");

        _medicationRepositoryMock.Verify(r => r.FindByIdAsync(medication.Id), Times.Once);
        _patientRepositoryMock.Verify(r => r.FindByIdAsync(patient.Id), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrowMedicationNotFound_WhenMedicationDoesNotExist()
    {
        // Arrange
        var medId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        _medicationRepositoryMock
            .Setup(r => r.FindByIdAsync(medId))
            .ReturnsAsync((MedicationEntity)null!);

        var sut = CreateSut();

        // Act
        var act = () => sut.GetByIdAsync(medId, userId);

        // Assert
        await act.Should().ThrowAsync<MedicationNotFound>();
        _medicationRepositoryMock.Verify(r => r.FindByIdAsync(medId), Times.Once);
        _patientRepositoryMock.Verify(r => r.FindByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrowPatientNotFound_WhenPatientDoesNotExist()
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
        var act = () => sut.GetByIdAsync(medication.Id, consumerId);

        // Assert
        await act.Should().ThrowAsync<PatientNotFound>();
        _medicationRepositoryMock.Verify(r => r.FindByIdAsync(medication.Id), Times.Once);
        _patientRepositoryMock.Verify(r => r.FindByIdAsync(medication.PatientId), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrowUserDontHavePermission_WhenUserIsNotOwnerNorCaregiver()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var unauthorizedUserId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente Teste", consumerId, "Obs");
        var medication = new MedicationEntity(patient.Id, "Dipirona", consumerId, 500m);

        _medicationRepositoryMock
            .Setup(r => r.FindByIdAsync(medication.Id))
            .ReturnsAsync(medication);

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        var sut = CreateSut();

        // Act
        var act = () => sut.GetByIdAsync(medication.Id, unauthorizedUserId);

        // Assert
        await act.Should().ThrowAsync<UserDontHavePermission>();
        _medicationRepositoryMock.Verify(r => r.FindByIdAsync(medication.Id), Times.Once);
        _patientRepositoryMock.Verify(r => r.FindByIdAsync(patient.Id), Times.Once);
    }
}
