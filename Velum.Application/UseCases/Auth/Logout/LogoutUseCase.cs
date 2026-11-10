using FluentValidation;
using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces;
using Velum.Application.Interfaces.UseCases.Auth;
using Velum.Application.UseCases.Auth.Logout.dto;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Application.UseCases.Auth.Logout;

public class LogoutUseCase(
    IValidator<LogoutDto> _validator,
    ITokenManager _tokenManager,
    IConsumerRefreshTokenRepository _consumerRefreshTokenRepository,
    ICaregiverRefreshTokenRepository _caregiverRefreshTokenRepository
) : ILogoutUseCase
{
    public async Task HandleAsync(LogoutDto data)
    {
        var validationResult = await _validator.ValidateAsync(data);
        if (!validationResult.IsValid) throw new ValidationException(validationResult.Errors);

        var tokenHash = _tokenManager.HashToken(data.RefreshToken);

        var consumerToken = await _consumerRefreshTokenRepository.FindByHashAsync(tokenHash);
        if (consumerToken != null)
        {
            consumerToken.Revoke();
            await _consumerRefreshTokenRepository.UpdateAsync(consumerToken);
            return;
        }

        var caregiverToken = await _caregiverRefreshTokenRepository.FindByHashAsync(tokenHash);
        if (caregiverToken != null)
        {
            caregiverToken.Revoke();
            await _caregiverRefreshTokenRepository.UpdateAsync(caregiverToken);
            return;
        }

        throw new RefreshTokenIsInvalid();
    }
}
