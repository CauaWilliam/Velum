namespace Velum.Application.UseCases.Commitment.dto.Create;

public class CreateCommitmentDto
{
    public Guid PatientId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime Time { get; set; }
}
