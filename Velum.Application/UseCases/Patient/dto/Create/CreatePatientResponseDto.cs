namespace Velum.Application.UseCase.Patient.Create.dto;

public class CreatePatientResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? Observation { get; set; }
    public Guid ConsumerId { get; set; }
}