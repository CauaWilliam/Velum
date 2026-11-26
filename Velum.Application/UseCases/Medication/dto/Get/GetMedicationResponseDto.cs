namespace Velum.Application.UseCases.Medication.dto.Get;

public class GetMedicationResponseDto
{
    public Guid Id { get; init; }
    public Guid PatientId { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal Dosage { get; init; }
    public Guid CreateByUserId { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? UpdatedAt { get; init; }
}
