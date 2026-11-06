namespace Velum.Application.UseCase.Caregiver.dto.Create;

public class CreateCaregiverDto
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string ConfirmedPassword { get; set; }
}