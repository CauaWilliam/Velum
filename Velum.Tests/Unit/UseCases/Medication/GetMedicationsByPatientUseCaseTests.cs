using FluentAssertions;
using Moq;
using Velum.Application.Functions.Errors;
using Velum.Application.UseCases.Medication;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Tests.Unit.UseCases.Medication;

public class GetMedicationsByPatientUseCaseTests
{
    private readonly Mock<IPatientRepository> _patientRepositoryMock = new();
    private readonly Mock<IMedicationRepository> _medicationRepositoryMock = new();

    private GetMedicationsByPatientUseCase CreateSut()
    {
        return new GetMedicationsByPatientUseCase(
            _patientRepositoryMock.Object,
            _medicationRepositoryMock.Object
        );
    }

    [Fact]
    public async Task GetByPatientIdAsync_ShouldReturnMedications_WhenUserIsOwnerConsumer()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente Teste", consumerId, "Obs");
        var med1 = new MedicationEntity(patient.Id, "Dipirona", consumerId, 500m);
        var med2 = new MedicationEntity(patient.Id, "Paracetamol", consumerId, 750m);

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        _medicationRepositoryMock
            .Setup(r => r.GetByPatientIdAsync(patient.Id))
            .ReturnsAsync(new List<MedicationEntity> { med1, med2 });

        var sut = CreateSut();

        // Act
        var result = await sut.GetByPatientIdAsync(patient.Id, consumerId);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.First().Name.Should().Be("Dipirona");
        result.Last().Name.Should().Be("Paracetamol");

        _patientRepositoryMock.Verify(r => r.FindByIdAsync(patient.Id), Times.Once);
        _medicationRepositoryMock.Verify(r => r.GetByPatientIdAsync(patient.Id), Times.Once);
    }

    [Fact]
    public async Task GetByPatientIdAsync_ShouldReturnMedications_WhenUserIsAssignedCaregiver()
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

        var med1 = new MedicationEntity(patient.Id, "Omeprazol", caregiverId, 20m);

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        _medicationRepositoryMock
            .Setup(r => r.GetByPatientIdAsync(patient.Id))
            .ReturnsAsync(new List<MedicationEntity> { med1 });

        var sut = CreateSut();

        // Act
        var result = await sut.GetByPatientIdAsync(patient.Id, caregiverId);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        result.First().Name.Should().Be("Omeprazol");

        _patientRepositoryMock.Verify(r => r.FindByIdAsync(patient.Id), Times.Once);
        _medicationRepositoryMock.Verify(r => r.GetByPatientIdAsync(patient.Id), Times.Once);
    }

    [Fact]
    public async Task GetByPatientIdAsync_ShouldThrowPatientNotFound_WhenPatientDoesNotExist()
    {
        // Arrange
        var patientId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patientId))
            .ReturnsAsync((PatientEntity)null!);

        var sut = CreateSut();

        // Act
        var act = () => sut.GetByPatientIdAsync(patientId, userId);

        // Assert
        await act.Should().ThrowAsync<PatientNotFound>();
        _patientRepositoryMock.Verify(r => r.FindByIdAsync(patientId), Times.Once);
        _medicationRepositoryMock.Verify(r => r.GetByPatientIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetByPatientIdAsync_ShouldThrowUserDontHavePermission_WhenUserIsNotOwnerNorCaregiver()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var unauthorizedUserId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente Teste", consumerId, "Obs");

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        var sut = CreateSut();

        // Act
        var act = () => sut.GetByPatientIdAsync(patient.Id, unauthorizedUserId);

        // Assert
        await act.Should().ThrowAsync<UserDontHavePermission>();
        _patientRepositoryMock.Verify(r => r.FindByIdAsync(patient.Id), Times.Once);
        _medicationRepositoryMock.Verify(r => r.GetByPatientIdAsync(It.IsAny<Guid>()), Times.Never);
    }
}
