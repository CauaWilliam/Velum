using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using Velum.Application.UseCases.Patient.Create;
using Velum.Application.UseCase.Patient.Create.dto;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Tests.Unit.UseCases.Patient;

public class CreatePatientUseCaseTests
{
    private readonly Mock<IValidator<CreatePatientDto>> _validatorMock = new();
    private readonly Mock<IConsumerRepository> _consumerRepositoryMock = new();
    private readonly Mock<IPatientRepository> _patientRepositoryMock = new();

    private CreatePatientUseCase CreateSut()
    {
        return new CreatePatientUseCase(
            _validatorMock.Object,
            _consumerRepositoryMock.Object,
            _patientRepositoryMock.Object
        );
    }

    [Fact]
    public async Task HandleAsync_ShouldReturnCreatedPatient_WhenDataIsValid()
    {
        // Arrange
        var dto = new CreatePatientDto { Name = "Paciente Teste", Observation = "Observações gerais" };
        var consumerId = Guid.NewGuid();
        var consumer = new ConsumerEntity("Consumer", "consumer@example.com", "hash", Role.Consumer);

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _consumerRepositoryMock
            .Setup(r => r.FindByIdAsync(consumerId))
            .ReturnsAsync(consumer);

        _patientRepositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<PatientEntity>()))
            .ReturnsAsync((PatientEntity p) => p);

        var sut = CreateSut();

        // Act
        var result = await sut.HandleAsync(dto, consumerId);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().NotBeEmpty();
        result.Name.Should().Be(dto.Name);
        result.Observation.Should().Be(dto.Observation);
        result.ConsumerId.Should().Be(consumerId);

        _validatorMock.Verify(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()), Times.Once);
        _consumerRepositoryMock.Verify(r => r.FindByIdAsync(consumerId), Times.Once);
        _patientRepositoryMock.Verify(r => r.CreateAsync(It.Is<PatientEntity>(p =>
            p.Name == dto.Name &&
            p.ConsumerId == consumerId &&
            p.Observations == dto.Observation
        )), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowValidationException_WhenDtoIsInvalid()
    {
        // Arrange
        var dto = new CreatePatientDto { Name = "" };
        var validationFailures = new[] { new ValidationFailure("Name", "Name is required") };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(validationFailures));

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(dto, Guid.NewGuid());

        // Assert
        await act.Should().ThrowAsync<ValidationException>();
        _consumerRepositoryMock.Verify(r => r.FindByIdAsync(It.IsAny<Guid>()), Times.Never);
        _patientRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<PatientEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowUnauthorizedAccessException_WhenConsumerDoesNotExist()
    {
        // Arrange
        var dto = new CreatePatientDto { Name = "Paciente Teste" };
        var consumerId = Guid.NewGuid();

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _consumerRepositoryMock
            .Setup(r => r.FindByIdAsync(consumerId))
            .ReturnsAsync((ConsumerEntity)null!);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(dto, consumerId);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        _patientRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<PatientEntity>()), Times.Never);
    }
}
