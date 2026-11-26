using FluentAssertions;
using Moq;
using Velum.Application.Functions.Errors;
using Velum.Application.UseCases.Patient;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Tests.Unit.UseCases.Patient;

public class GetPatientByIdUseCaseTests
{
    private readonly Mock<IPatientRepository> _patientRepositoryMock = new();

    private GetPatientByIdUseCase CreateSut()
    {
        return new GetPatientByIdUseCase(_patientRepositoryMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnPatientDetails_WhenUserIsConsumerOwner()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente Teste", consumerId, "Observações gerais");

        var caregiverId = Guid.NewGuid();
        var caregiver = new CaregiverEntity("Cuidador Teste", "caregiver@test.com", consumerId, "hash", Role.Caregiver)
        {
            Id = caregiverId
        };
        patient.Caregivers.Add(caregiver);

        var medication = new MedicationEntity(patient.Id, "Dipirona", consumerId, 500m);
        patient.Medications.Add(medication);

        var commitmentTime = DateTime.UtcNow.AddDays(1);
        var commitment = new CommitmentEntity(patient.Id, "Consulta Médica", consumerId, commitmentTime);
        patient.Commitments.Add(commitment);

        _patientRepositoryMock
            .Setup(r => r.FindByIdWithDetailsAsync(patient.Id))
            .ReturnsAsync(patient);

        var sut = CreateSut();

        // Act
        var result = await sut.GetByIdAsync(patient.Id, consumerId);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(patient.Id);
        result.Name.Should().Be("Paciente Teste");
        result.Observations.Should().Be("Observações gerais");
        result.ConsumerId.Should().Be(consumerId);

        result.Caregivers.Should().HaveCount(1);
        result.Caregivers.First().Id.Should().Be(caregiverId);
        result.Caregivers.First().Name.Should().Be("Cuidador Teste");

        result.Medications.Should().HaveCount(1);
        result.Medications.First().Id.Should().Be(medication.Id);
        result.Medications.First().Name.Should().Be("Dipirona");
        result.Medications.First().Dosage.Should().Be(500m);

        result.Commitments.Should().HaveCount(1);
        result.Commitments.First().Id.Should().Be(commitment.Id);
        result.Commitments.First().Name.Should().Be("Consulta Médica");
        result.Commitments.First().Time.Should().Be(commitmentTime);

        _patientRepositoryMock.Verify(r => r.FindByIdWithDetailsAsync(patient.Id), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnPatientDetails_WhenUserIsAssignedCaregiver()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var caregiverId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente Teste", consumerId, "Observações");

        var caregiver = new CaregiverEntity("Cuidador Teste", "caregiver@test.com", consumerId, "hash", Role.Caregiver)
        {
            Id = caregiverId
        };
        patient.Caregivers.Add(caregiver);

        _patientRepositoryMock
            .Setup(r => r.FindByIdWithDetailsAsync(patient.Id))
            .ReturnsAsync(patient);

        var sut = CreateSut();

        // Act
        var result = await sut.GetByIdAsync(patient.Id, caregiverId);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(patient.Id);
        result.Name.Should().Be(patient.Name);
        result.ConsumerId.Should().Be(consumerId);
        result.Caregivers.Should().ContainSingle(c => c.Id == caregiverId);

        _patientRepositoryMock.Verify(r => r.FindByIdWithDetailsAsync(patient.Id), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnEmptyCollections_WhenPatientHasNoDetails()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente Sem Detalhes", consumerId, null!);

        _patientRepositoryMock
            .Setup(r => r.FindByIdWithDetailsAsync(patient.Id))
            .ReturnsAsync(patient);

        var sut = CreateSut();

        // Act
        var result = await sut.GetByIdAsync(patient.Id, consumerId);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(patient.Id);
        result.Caregivers.Should().BeEmpty();
        result.Medications.Should().BeEmpty();
        result.Commitments.Should().BeEmpty();

        _patientRepositoryMock.Verify(r => r.FindByIdWithDetailsAsync(patient.Id), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrowPatientNotFound_WhenPatientDoesNotExist()
    {
        // Arrange
        var patientId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        _patientRepositoryMock
            .Setup(r => r.FindByIdWithDetailsAsync(patientId))
            .ReturnsAsync((PatientEntity)null!);

        var sut = CreateSut();

        // Act
        var act = () => sut.GetByIdAsync(patientId, userId);

        // Assert
        await act.Should().ThrowAsync<PatientNotFound>();
        _patientRepositoryMock.Verify(r => r.FindByIdWithDetailsAsync(patientId), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrowUserDontHavePermission_WhenUserIsNotOwnerNorAssignedCaregiver()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var unauthorizedUserId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente Teste", consumerId, "Obs");

        _patientRepositoryMock
            .Setup(r => r.FindByIdWithDetailsAsync(patient.Id))
            .ReturnsAsync(patient);

        var sut = CreateSut();

        // Act
        var act = () => sut.GetByIdAsync(patient.Id, unauthorizedUserId);

        // Assert
        await act.Should().ThrowAsync<UserDontHavePermission>();
        _patientRepositoryMock.Verify(r => r.FindByIdWithDetailsAsync(patient.Id), Times.Once);
    }
}
