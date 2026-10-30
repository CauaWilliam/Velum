using Velum.Application.UseCase.Auth.Login.dto;
using Velum.Domain.Entities;

namespace Velum.Application.Interfaces.UseCases.Auth;

public interface ICaregiverLoginUseCase
{
    Task<LoginResponseDto> LoginAsync(LoginDto dto);
}