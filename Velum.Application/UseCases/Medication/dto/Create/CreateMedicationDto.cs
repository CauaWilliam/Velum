namespace Velum.Application.UseCases.Medication.dto.Create;

public class CreateMedicationDto
{
    public Guid PatientId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Dosage { get; set; }
}
