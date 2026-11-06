using FluentValidation.TestHelper;
using Velum.Application.UseCases.Patient.dto.SetCaregiver;

namespace Velum.Tests.Unit.Validators;

public class SetCaregiverDtoValidatorTests
{
    private readonly SetCaregiverDtoValidator _validator = new();

    [Fact]
    public void ShouldNotHaveErrors_WhenDtoIsValid()
    {
        // Arrange
        var dto = new SetCaregiverDto { PatientId = Guid.NewGuid(), CaregiverId = Guid.NewGuid() };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void ShouldHaveError_WhenPatientIdIsEmpty()
    {
        // Arrange
        var dto = new SetCaregiverDto { PatientId = Guid.Empty, CaregiverId = Guid.NewGuid() };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.PatientId)
            .WithErrorMessage("Please specify a patientId.");
    }

    [Fact]
    public void ShouldHaveError_WhenCaregiverIdIsEmpty()
    {
        // Arrange
        var dto = new SetCaregiverDto { PatientId = Guid.NewGuid(), CaregiverId = Guid.Empty };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.CaregiverId)
            .WithErrorMessage("Please specify a caregiverId.");
    }
}
