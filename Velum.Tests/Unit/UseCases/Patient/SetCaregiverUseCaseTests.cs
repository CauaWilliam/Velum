using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using Velum.Application.Functions.Errors;
using Velum.Application.UseCases.Patient;
using Velum.Application.UseCases.Patient.dto.SetCaregiver;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Tests.Unit.UseCases.Patient;

public class SetCaregiverUseCaseTests
{
    private readonly Mock<IValidator<SetCaregiverDto>> _validatorMock = new();
    private readonly Mock<IPatientRepository> _patientRepositoryMock = new();
    private readonly Mock<ICaregiverRepository> _caregiverRepositoryMock = new();

    private SetCaregiverUseCase CreateSut()
    {
        return new SetCaregiverUseCase(
            _validatorMock.Object,
            _patientRepositoryMock.Object,
            _caregiverRepositoryMock.Object
        );
    }

    [Fact]
    public async Task HandleAsync_ShouldAssociateCaregiverAndReturnResponse_WhenValid()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var caregiverId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente", consumerId, "Obs");
        var caregiver = new CaregiverEntity("Cuidador", "cuidador@example.com", consumerId, "hash", Role.Caregiver)
        {
            Id = caregiverId,
        };

        var dto = new SetCaregiverDto { PatientId = patient.Id, CaregiverId = caregiverId };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        _caregiverRepositoryMock
            .Setup(r => r.GetByIdAsync(caregiverId))
            .ReturnsAsync(caregiver);

        _patientRepositoryMock
            .Setup(r => r.AddCaregiverAsync(patient, caregiver))
            .Returns(Task.CompletedTask);

        var sut = CreateSut();

        // Act
        var result = await sut.HandleAsync(dto, consumerId);

        // Assert
        result.Should().NotBeNull();
        result.CaregiverId.Should().Be(caregiverId);
        result.CaregiverName.Should().Be(caregiver.Name);
        result.PatientId.Should().Be(patient.Id);
        result.PatientName.Should().Be(patient.Name);

        _validatorMock.Verify(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()), Times.Once);
        _patientRepositoryMock.Verify(r => r.FindByIdAsync(patient.Id), Times.Once);
        _caregiverRepositoryMock.Verify(r => r.GetByIdAsync(caregiverId), Times.Once);
        _patientRepositoryMock.Verify(r => r.AddCaregiverAsync(patient, caregiver), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowValidationException_WhenDtoIsInvalid()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var dto = new SetCaregiverDto { PatientId = Guid.Empty, CaregiverId = Guid.Empty };
        var validationFailures = new[] { new ValidationFailure("PatientId", "Invalid PatientId") };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(validationFailures));

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(dto, consumerId);

        // Assert
        await act.Should().ThrowAsync<ValidationException>();
        _patientRepositoryMock.Verify(r => r.FindByIdAsync(It.IsAny<Guid>()), Times.Never);
        _caregiverRepositoryMock.Verify(r => r.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowUserNotFound_WhenCaregiverIsNull()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var caregiverId = Guid.NewGuid();

        var patient = new PatientEntity("Paciente", consumerId, "Obs");
        var dto = new SetCaregiverDto { PatientId = patient.Id, CaregiverId = caregiverId };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        _caregiverRepositoryMock
            .Setup(r => r.GetByIdAsync(caregiverId))
            .ReturnsAsync((CaregiverEntity)null!);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(dto, consumerId);

        // Assert
        await act.Should().ThrowAsync<UserNotFound>();
        _patientRepositoryMock.Verify(r => r.AddCaregiverAsync(It.IsAny<PatientEntity>(), It.IsAny<CaregiverEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowUserNotFound_WhenPatientIsNull()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var caregiverId = Guid.NewGuid();
        var caregiver = new CaregiverEntity("Cuidador", "cuidador@example.com", consumerId, "hash", Role.Caregiver)
        {
            Id = caregiverId
        };
        var dto = new SetCaregiverDto { PatientId = Guid.NewGuid(), CaregiverId = caregiverId };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(dto.PatientId))
            .ReturnsAsync((PatientEntity)null!);

        _caregiverRepositoryMock
            .Setup(r => r.GetByIdAsync(caregiverId))
            .ReturnsAsync(caregiver);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(dto, consumerId);

        // Assert
        await act.Should().ThrowAsync<UserNotFound>();
        _patientRepositoryMock.Verify(r => r.AddCaregiverAsync(It.IsAny<PatientEntity>(), It.IsAny<CaregiverEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowException_WhenCaregiverAlreadyAssociatedWithPatient()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var caregiverId = Guid.NewGuid();

        var patient = new PatientEntity("Paciente", consumerId, "Obs");
        var caregiver = new CaregiverEntity("Cuidador", "cuidador@example.com", consumerId, "hash", Role.Caregiver)
        {
            Id = caregiverId
        };
        var dto = new SetCaregiverDto { PatientId = patient.Id, CaregiverId = caregiverId };
        patient.Caregivers.Add(caregiver);

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        _caregiverRepositoryMock
            .Setup(r => r.GetByIdAsync(caregiverId))
            .ReturnsAsync(caregiver);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(dto, consumerId);

        // Assert
        await act.Should().ThrowAsync<Exception>().WithMessage("*Cuidador ja associado ao paciente*");
        _patientRepositoryMock.Verify(r => r.AddCaregiverAsync(It.IsAny<PatientEntity>(), It.IsAny<CaregiverEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowUserDontHavePermission_WhenPatientBelongsToAnotherConsumer()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var otherConsumerId = Guid.NewGuid();
        var caregiverId = Guid.NewGuid();

        var patient = new PatientEntity("Paciente", otherConsumerId, "Obs");
        var caregiver = new CaregiverEntity("Cuidador", "cuidador@example.com", consumerId, "hash", Role.Caregiver)
        {
            Id = caregiverId
        };
        var dto = new SetCaregiverDto { PatientId = patient.Id, CaregiverId = caregiverId };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        _caregiverRepositoryMock
            .Setup(r => r.GetByIdAsync(caregiverId))
            .ReturnsAsync(caregiver);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(dto, consumerId);

        // Assert
        await act.Should().ThrowAsync<UserDontHavePermission>();
        _patientRepositoryMock.Verify(r => r.AddCaregiverAsync(It.IsAny<PatientEntity>(), It.IsAny<CaregiverEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowUserDontHavePermission_WhenCaregiverBelongsToAnotherConsumer()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var otherConsumerId = Guid.NewGuid();
        var caregiverId = Guid.NewGuid();

        var patient = new PatientEntity("Paciente", consumerId, "Obs");
        var caregiver = new CaregiverEntity("Cuidador", "cuidador@example.com", otherConsumerId, "hash", Role.Caregiver)
        {
            Id = caregiverId
        };
        var dto = new SetCaregiverDto { PatientId = patient.Id, CaregiverId = caregiverId };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        _caregiverRepositoryMock
            .Setup(r => r.GetByIdAsync(caregiverId))
            .ReturnsAsync(caregiver);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(dto, consumerId);

        // Assert
        await act.Should().ThrowAsync<UserDontHavePermission>();
        _patientRepositoryMock.Verify(r => r.AddCaregiverAsync(It.IsAny<PatientEntity>(), It.IsAny<CaregiverEntity>()), Times.Never);
    }
}
