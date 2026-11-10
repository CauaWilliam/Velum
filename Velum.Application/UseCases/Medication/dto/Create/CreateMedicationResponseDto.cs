namespace Velum.Application.UseCases.Medication.dto.Create;

public class CreateMedicationResponseDto
{
    public Guid Id { get; set; }
    public Guid PatientId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Dosage { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
