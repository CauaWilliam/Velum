namespace Velum.Application.UseCase.Consumer.dto.create;

public class CreateConsumerDto
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string ConfirmedPassword { get; set; }
}