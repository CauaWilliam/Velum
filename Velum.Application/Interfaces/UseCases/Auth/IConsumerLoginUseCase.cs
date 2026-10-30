using Velum.Application.UseCase.Auth.Login.dto;

namespace Velum.Application.Interfaces.UseCases.Auth;

public interface IConsumerLoginUseCase
{
    public Task<LoginResponseDto> LoginAsync(LoginDto data);
}