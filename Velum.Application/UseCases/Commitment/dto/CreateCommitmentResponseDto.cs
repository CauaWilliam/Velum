namespace Velum.Application.UseCases.Commitment.dto.Create;

public class CreateCommitmentResponseDto
{
    public Guid Id { get; set; }
    public Guid PatientId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime Time { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
