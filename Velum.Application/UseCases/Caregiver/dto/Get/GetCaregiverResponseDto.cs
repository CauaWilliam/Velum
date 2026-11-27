namespace Velum.Application.UseCase.Caregiver.dto.Get;

public class GetCaregiverResponseDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public Guid ConsumerId { get; init; }
    public string? ConsumerName { get; init; }
    public DateTimeOffset? CreatedAt { get; init; }
}
