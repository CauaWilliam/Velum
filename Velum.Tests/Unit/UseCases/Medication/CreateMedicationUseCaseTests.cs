using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using Velum.Application.Functions.Errors;
using Velum.Application.UseCases.Medication;
using Velum.Application.UseCases.Medication.dto.Create;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Tests.Unit.UseCases.Medication;

public class CreateMedicationUseCaseTests
{
    private readonly Mock<IValidator<CreateMedicationDto>> _validatorMock = new();
    private readonly Mock<IPatientRepository> _patientRepositoryMock = new();
    private readonly Mock<IMedicationRepository> _medicationRepositoryMock = new();

    private CreateMedicationUseCase CreateSut()
    {
        return new CreateMedicationUseCase(
            _validatorMock.Object,
            _patientRepositoryMock.Object,
            _medicationRepositoryMock.Object
        );
    }

    [Fact]
    public async Task HandleAsync_ShouldCreateMedication_WhenUserIsConsumerOwner()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente", consumerId, "Observações");
        var dto = new CreateMedicationDto
        {
            PatientId = patient.Id,
            Name = "Dipirona",
            Dosage = 500m
        };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        _medicationRepositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<MedicationEntity>()))
            .ReturnsAsync((MedicationEntity m) => m);

        var sut = CreateSut();

        // Act
        var result = await sut.HandleAsync(dto, consumerId);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Dipirona");
        result.Dosage.Should().Be(500m);
        result.PatientId.Should().Be(patient.Id);
        _medicationRepositoryMock.Verify(r => r.CreateAsync(It.Is<MedicationEntity>(m =>
            m.PatientId == patient.Id &&
            m.Name == "Dipirona" &&
            m.Dosage == 500m &&
            m.CreateByUserId == consumerId
        )), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_ShouldCreateMedication_WhenUserIsAssignedCaregiver()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var caregiverId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente", consumerId, "Observações");
        var caregiver = new CaregiverEntity("Cuidador", "caregiver@test.com", consumerId, "hash", Role.Caregiver)
        {
            Id = caregiverId
        };
        patient.Caregivers.Add(caregiver);

        var dto = new CreateMedicationDto
        {
            PatientId = patient.Id,
            Name = "Paracetamol",
            Dosage = 750m
        };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        _medicationRepositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<MedicationEntity>()))
            .ReturnsAsync((MedicationEntity m) => m);

        var sut = CreateSut();

        // Act
        var result = await sut.HandleAsync(dto, caregiverId);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Paracetamol");
        _medicationRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<MedicationEntity>()), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowValidationException_WhenDtoIsInvalid()
    {
        // Arrange
        var dto = new CreateMedicationDto { PatientId = Guid.Empty, Name = "", Dosage = -1m };
        var validationFailures = new[] { new ValidationFailure("Name", "O nome é obrigatório") };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(validationFailures));

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(dto, Guid.NewGuid());

        // Assert
        await act.Should().ThrowAsync<ValidationException>();
        _patientRepositoryMock.Verify(r => r.FindByIdAsync(It.IsAny<Guid>()), Times.Never);
        _medicationRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<MedicationEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowPatientNotFound_WhenPatientDoesNotExist()
    {
        // Arrange
        var dto = new CreateMedicationDto
        {
            PatientId = Guid.NewGuid(),
            Name = "Aspirina",
            Dosage = 100m
        };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(dto.PatientId))
            .ReturnsAsync((PatientEntity)null!);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(dto, Guid.NewGuid());

        // Assert
        await act.Should().ThrowAsync<PatientNotFound>();
        _medicationRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<MedicationEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowUserDontHavePermission_WhenUserIsNotOwnerNorCaregiver()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var unauthorizedUserId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente", consumerId, "Observações");

        var dto = new CreateMedicationDto
        {
            PatientId = patient.Id,
            Name = "Omeprazol",
            Dosage = 20m
        };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(dto, unauthorizedUserId);

        // Assert
        await act.Should().ThrowAsync<UserDontHavePermission>();
        _medicationRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<MedicationEntity>()), Times.Never);
    }
}
