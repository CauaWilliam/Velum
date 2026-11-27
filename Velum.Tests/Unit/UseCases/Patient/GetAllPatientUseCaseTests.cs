using FluentAssertions;
using Moq;
using Velum.Application.UseCases.Patient;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Tests.Unit.UseCases.Patient;

public class GetAllPatientUseCaseTests
{
    private readonly Mock<IPatientRepository> _patientRepositoryMock = new();

    private GetAllPatientUseCase CreateSut() => new(_patientRepositoryMock.Object);

    [Fact]
    public async Task GetAllAsync_ShouldReturnEmptyList_WhenConsumerHasNoPatients()
    {
        // Arrange
        var consumerId = Guid.NewGuid();

        _patientRepositoryMock
            .Setup(r => r.GetByConsumerIdAsync(consumerId, 1, 10))
            .ReturnsAsync(new List<PatientEntity>());

        var sut = CreateSut();

        // Act
        var result = await sut.GetAllAsync(consumerId, 1, 10);

        // Assert
        result.Should().BeEmpty();
        _patientRepositoryMock.Verify(r => r.GetByConsumerIdAsync(consumerId, 1, 10), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnMappedPatients_WhenConsumerHasPatients()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente", consumerId, "Obs");

        _patientRepositoryMock
            .Setup(r => r.GetByConsumerIdAsync(consumerId, 1, 10))
            .ReturnsAsync(new List<PatientEntity> { patient });

        var sut = CreateSut();

        // Act
        var result = await sut.GetAllAsync(consumerId, 1, 10);

        // Assert
        result.Should().HaveCount(1);
        result[0].Id.Should().Be(patient.Id);
        result[0].Name.Should().Be(patient.Name);
        result[0].ConsumerId.Should().Be(consumerId);
    }
}
