using FluentAssertions;
using Velum.Application.UseCases.Medication.dto.Create;

namespace Velum.Tests.Unit.Validators;

public class CreateMedicationDtoValidatorTests
{
    private readonly CreateMedicationDtoValidator _validator = new();

    [Fact]
    public void Validate_ShouldPass_WhenDtoIsValid()
    {
        var dto = new CreateMedicationDto
        {
            PatientId = Guid.NewGuid(),
            Name = "Amoxicilina",
            Dosage = 500m
        };

        var result = _validator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_ShouldFail_WhenPatientIdIsEmpty()
    {
        var dto = new CreateMedicationDto
        {
            PatientId = Guid.Empty,
            Name = "Amoxicilina",
            Dosage = 500m
        };

        var result = _validator.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "PatientId");
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void Validate_ShouldFail_WhenNameIsEmpty(string? invalidName)
    {
        var dto = new CreateMedicationDto
        {
            PatientId = Guid.NewGuid(),
            Name = invalidName!,
            Dosage = 500m
        };

        var result = _validator.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    [Fact]
    public void Validate_ShouldFail_WhenNameExceeds100Characters()
    {
        var dto = new CreateMedicationDto
        {
            PatientId = Guid.NewGuid(),
            Name = new string('A', 101),
            Dosage = 500m
        };

        var result = _validator.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Validate_ShouldFail_WhenDosageIsZeroOrNegative(decimal invalidDosage)
    {
        var dto = new CreateMedicationDto
        {
            PatientId = Guid.NewGuid(),
            Name = "Amoxicilina",
            Dosage = invalidDosage
        };

        var result = _validator.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Dosage");
    }
}
