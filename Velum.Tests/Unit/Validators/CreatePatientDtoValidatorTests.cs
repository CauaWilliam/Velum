using FluentValidation.TestHelper;
using Velum.Application.UseCase.Patient.Create.dto;

namespace Velum.Tests.Unit.Validators;

public class CreatePatientDtoValidatorTests
{
    private readonly CreatePatientDtoValidator _validator = new();

    [Fact]
    public void ShouldNotHaveErrors_WhenDtoIsValid()
    {
        // Arrange
        var dto = new CreatePatientDto { Name = "Paciente Válido", Observation = "Observações gerais" };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ShouldHaveError_WhenNameIsEmpty(string? invalidName)
    {
        // Arrange
        var dto = new CreatePatientDto { Name = invalidName! };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Name)
            .WithErrorMessage("Name is required");
    }

    [Fact]
    public void ShouldHaveError_WhenNameExceeds200Characters()
    {
        // Arrange
        var dto = new CreatePatientDto { Name = new string('p', 201) };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }
}
