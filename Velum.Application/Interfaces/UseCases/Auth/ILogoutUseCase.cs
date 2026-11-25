using Velum.Application.UseCases.Auth.Logout.dto;

namespace Velum.Application.Interfaces.UseCases.Auth;

public interface ILogoutUseCase
{
    Task HandleAsync(LogoutDto data);
}
