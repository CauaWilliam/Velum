using FluentAssertions;
using Velum.Application.UseCases.Commitment.dto.Create;

namespace Velum.Tests.Unit.Validators;

public class CreateCommitmentDtoValidatorTests
{
    private readonly CreateCommitmentDtoValidator _validator = new();

    [Fact]
    public void Validate_ShouldPass_WhenDtoIsValid()
    {
        var dto = new CreateCommitmentDto
        {
            PatientId = Guid.NewGuid(),
            Name = "Consulta de Rotina",
            Time = DateTime.UtcNow.AddDays(1)
        };

        var result = _validator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_ShouldFail_WhenPatientIdIsEmpty()
    {
        var dto = new CreateCommitmentDto
        {
            PatientId = Guid.Empty,
            Name = "Consulta de Rotina",
            Time = DateTime.UtcNow.AddDays(1)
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
        var dto = new CreateCommitmentDto
        {
            PatientId = Guid.NewGuid(),
            Name = invalidName!,
            Time = DateTime.UtcNow.AddDays(1)
        };

        var result = _validator.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    [Fact]
    public void Validate_ShouldFail_WhenNameExceeds100Characters()
    {
        var dto = new CreateCommitmentDto
        {
            PatientId = Guid.NewGuid(),
            Name = new string('B', 101),
            Time = DateTime.UtcNow.AddDays(1)
        };

        var result = _validator.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    [Fact]
    public void Validate_ShouldFail_WhenTimeIsDefault()
    {
        var dto = new CreateCommitmentDto
        {
            PatientId = Guid.NewGuid(),
            Name = "Consulta de Rotina",
            Time = default
        };

        var result = _validator.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Time");
    }
}
