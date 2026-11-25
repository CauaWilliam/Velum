namespace Velum.Application.UseCases.Commitment.dto.Create;

public class GetCommitmentResponseDto
{
    public Guid Id { get; set; }
    public Guid PatientId { get; set; }
    public string Name { get; set; }
    public DateTime Time { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}