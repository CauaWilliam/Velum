namespace Velum.Application.UseCase.Caregiver.dto.Get;

public class GetAllCaregiverDto
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public Guid ConsumerId { get; init; }
    public string ConsumerName { get; init; }
}