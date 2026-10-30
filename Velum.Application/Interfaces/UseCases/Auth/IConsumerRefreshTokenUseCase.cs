using Velum.Application.UseCase.Auth.Login.dto;
using Velum.Application.UseCase.Auth.Refresh.dto;

namespace Velum.Application.Interfaces.UseCases.Auth;

public interface IConsumerRefreshTokenUseCase
{
    public Task<LoginResponseDto> RefreshAsync(RefreshTokenDto data);
}