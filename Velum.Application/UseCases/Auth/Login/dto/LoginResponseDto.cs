namespace Velum.Application.UseCase.Auth.Login.dto;

public class LoginResponseDto
{
    public string acessToken  { get; set; }
    public string refreshToken { get; set; }
}