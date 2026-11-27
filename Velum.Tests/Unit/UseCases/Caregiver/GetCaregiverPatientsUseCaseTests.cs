using FluentAssertions;
using Moq;
using Velum.Application.Functions.Errors;
using Velum.Application.UseCase.Caregiver;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Tests.Unit.UseCases.Caregiver;

public class GetCaregiverPatientsUseCaseTests
{
    private readonly Mock<ICaregiverRepository> _caregiverRepositoryMock = new();
    private readonly Mock<IPatientRepository> _patientRepositoryMock = new();

    private GetCaregiverPatientsUseCase CreateSut()
    {
        return new GetCaregiverPatientsUseCase(
            _caregiverRepositoryMock.Object,
            _patientRepositoryMock.Object
        );
    }

    [Fact]
    public async Task GetPatientsAsync_ShouldReturnMappedPatients_WhenCaregiverExists()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var caregiverId = Guid.NewGuid();
        var caregiver = new CaregiverEntity("Cuidador Teste", "caregiver@test.com", consumerId, "hash", Role.Caregiver)
        {
            Id = caregiverId
        };

        var patient = new PatientEntity("Paciente 1", consumerId, "Obs 1");
        patient.Caregivers.Add(caregiver);

        var medication = new MedicationEntity(patient.Id, "Remédio", consumerId, 10m);
        patient.Medications.Add(medication);

        var commitmentTime = DateTime.UtcNow.AddDays(2);
        var commitment = new CommitmentEntity(patient.Id, "Fisioterapia", consumerId, commitmentTime);
        patient.Commitments.Add(commitment);

        var patientsList = new List<PatientEntity> { patient };

        _caregiverRepositoryMock
            .Setup(r => r.FindByIdAsync(caregiverId))
            .ReturnsAsync(caregiver);

        _patientRepositoryMock
            .Setup(r => r.GetByCaregiverIdAsync(caregiverId))
            .ReturnsAsync(patientsList);

        var sut = CreateSut();

        // Act
        var result = await sut.GetPatientsAsync(caregiverId);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(1);

        var pDto = result.First();
        pDto.Id.Should().Be(patient.Id);
        pDto.Name.Should().Be("Paciente 1");
        pDto.Observations.Should().Be("Obs 1");
        pDto.ConsumerId.Should().Be(consumerId);

        pDto.Caregivers.Should().HaveCount(1);
        pDto.Caregivers.First().Id.Should().Be(caregiverId);
        pDto.Caregivers.First().Name.Should().Be("Cuidador Teste");

        pDto.Medications.Should().HaveCount(1);
        pDto.Medications.First().Id.Should().Be(medication.Id);
        pDto.Medications.First().Name.Should().Be("Remédio");
        pDto.Medications.First().Dosage.Should().Be(10m);

        pDto.Commitments.Should().HaveCount(1);
        pDto.Commitments.First().Id.Should().Be(commitment.Id);
        pDto.Commitments.First().Name.Should().Be("Fisioterapia");
        pDto.Commitments.First().Time.Should().Be(commitmentTime);

        _caregiverRepositoryMock.Verify(r => r.FindByIdAsync(caregiverId), Times.Once);
        _patientRepositoryMock.Verify(r => r.GetByCaregiverIdAsync(caregiverId), Times.Once);
    }

    [Fact]
    public async Task GetPatientsAsync_ShouldReturnEmptyList_WhenCaregiverHasNoPatients()
    {
        // Arrange
        var caregiverId = Guid.NewGuid();
        var caregiver = new CaregiverEntity("Cuidador Teste", "caregiver@test.com", Guid.NewGuid(), "hash", Role.Caregiver)
        {
            Id = caregiverId
        };

        _caregiverRepositoryMock
            .Setup(r => r.FindByIdAsync(caregiverId))
            .ReturnsAsync(caregiver);

        _patientRepositoryMock
            .Setup(r => r.GetByCaregiverIdAsync(caregiverId))
            .ReturnsAsync(new List<PatientEntity>());

        var sut = CreateSut();

        // Act
        var result = await sut.GetPatientsAsync(caregiverId);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();

        _caregiverRepositoryMock.Verify(r => r.FindByIdAsync(caregiverId), Times.Once);
        _patientRepositoryMock.Verify(r => r.GetByCaregiverIdAsync(caregiverId), Times.Once);
    }

    [Fact]
    public async Task GetPatientsAsync_ShouldThrowUserNotFound_WhenCaregiverDoesNotExist()
    {
        // Arrange
        var caregiverId = Guid.NewGuid();

        _caregiverRepositoryMock
            .Setup(r => r.FindByIdAsync(caregiverId))
            .ReturnsAsync((CaregiverEntity)null!);

        var sut = CreateSut();

        // Act
        var act = () => sut.GetPatientsAsync(caregiverId);

        // Assert
        await act.Should().ThrowAsync<UserNotFound>();
        _caregiverRepositoryMock.Verify(r => r.FindByIdAsync(caregiverId), Times.Once);
        _patientRepositoryMock.Verify(r => r.GetByCaregiverIdAsync(It.IsAny<Guid>()), Times.Never);
    }
}
