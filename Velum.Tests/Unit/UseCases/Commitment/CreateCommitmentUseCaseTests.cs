using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using Velum.Application.Functions.Errors;
using Velum.Application.UseCases.Commitment;
using Velum.Application.UseCases.Commitment.dto.Create;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Tests.Unit.UseCases.Commitment;

public class CreateCommitmentUseCaseTests
{
    private readonly Mock<IValidator<CreateCommitmentDto>> _validatorMock = new();
    private readonly Mock<IPatientRepository> _patientRepositoryMock = new();
    private readonly Mock<ICommitmentRepository> _commitmentRepositoryMock = new();

    private CreateCommitmentUseCase CreateSut()
    {
        return new CreateCommitmentUseCase(
            _validatorMock.Object,
            _patientRepositoryMock.Object,
            _commitmentRepositoryMock.Object
        );
    }

    [Fact]
    public async Task HandleAsync_ShouldCreateCommitment_WhenUserIsConsumerOwner()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente", consumerId, "Observações");
        var appointmentTime = DateTime.UtcNow.AddDays(1);
        var dto = new CreateCommitmentDto
        {
            PatientId = patient.Id,
            Name = "Consulta Cardiologista",
            Time = appointmentTime
        };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        _commitmentRepositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<CommitmentEntity>()))
            .ReturnsAsync((CommitmentEntity c) => c);

        var sut = CreateSut();

        // Act
        var result = await sut.HandleAsync(dto, consumerId);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Consulta Cardiologista");
        result.Time.Should().Be(appointmentTime);
        result.PatientId.Should().Be(patient.Id);
        _commitmentRepositoryMock.Verify(r => r.CreateAsync(It.Is<CommitmentEntity>(c =>
            c.PatientId == patient.Id &&
            c.Name == "Consulta Cardiologista" &&
            c.CreateByUserId == consumerId &&
            c.Time == appointmentTime
        )), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_ShouldCreateCommitment_WhenUserIsAssignedCaregiver()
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
        var appointmentTime = DateTime.UtcNow.AddDays(2);

        var dto = new CreateCommitmentDto
        {
            PatientId = patient.Id,
            Name = "Sessão Fisioterapia",
            Time = appointmentTime
        };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _patientRepositoryMock
            .Setup(r => r.FindByIdAsync(patient.Id))
            .ReturnsAsync(patient);

        _commitmentRepositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<CommitmentEntity>()))
            .ReturnsAsync((CommitmentEntity c) => c);

        var sut = CreateSut();

        // Act
        var result = await sut.HandleAsync(dto, caregiverId);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Sessão Fisioterapia");
        _commitmentRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<CommitmentEntity>()), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowValidationException_WhenDtoIsInvalid()
    {
        // Arrange
        var dto = new CreateCommitmentDto { PatientId = Guid.Empty, Name = "", Time = default };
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
        _commitmentRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<CommitmentEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowPatientNotFound_WhenPatientDoesNotExist()
    {
        // Arrange
        var dto = new CreateCommitmentDto
        {
            PatientId = Guid.NewGuid(),
            Name = "Exame de Sangue",
            Time = DateTime.UtcNow.AddDays(3)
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
        _commitmentRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<CommitmentEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowUserDontHavePermission_WhenUserIsNotOwnerNorCaregiver()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var unauthorizedUserId = Guid.NewGuid();
        var patient = new PatientEntity("Paciente", consumerId, "Observações");

        var dto = new CreateCommitmentDto
        {
            PatientId = patient.Id,
            Name = "Consulta Oftalmologista",
            Time = DateTime.UtcNow.AddDays(4)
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
        _commitmentRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<CommitmentEntity>()), Times.Never);
    }
}
