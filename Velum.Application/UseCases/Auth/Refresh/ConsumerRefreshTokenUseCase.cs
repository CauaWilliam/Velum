using FluentValidation;
using Microsoft.Extensions.Configuration;
using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces;
using Velum.Application.Interfaces.UseCases.Auth;
using Velum.Application.UseCase.Auth.Login.dto;
using Velum.Application.UseCase.Auth.Refresh.dto;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Application.UseCase.Auth.Refresh;

public class ConsumerRefreshTokenUseCase(
    ITokenManager _tokenManager,
    IConsumerRepository consumerRepository,
    IConfiguration _configuration,
    IConsumerRefreshTokenRepository consumerRefreshTokenRepository,
    IValidator<RefreshTokenDto> _validator
) : IConsumerRefreshTokenUseCase
{
    public async Task<LoginResponseDto> RefreshAsync(RefreshTokenDto data)
    {
        var validateResult = await _validator.ValidateAsync(data);
        if (!validateResult.IsValid) throw new ValidationException(validateResult.Errors);

        var currentHash = _tokenManager.HashToken(data.RefreshToken);
        var storedToken = await consumerRefreshTokenRepository.FindByHashAsync(currentHash);
        
        if (storedToken is null || !storedToken.IsValid()) throw new RefreshTokenIsInvalid();
        
        var user = await consumerRepository.FindByIdAsync(storedToken.UserId);
        if (user is null) throw new RefreshTokenIsInvalid();

        var refreshToken = _tokenManager.GenerateRefreshToken();
        var newHash = _tokenManager.HashToken(refreshToken);
        var accessToken = _tokenManager.GenerateToken(user);
        
        var expiresInDays = _configuration.GetValue<int>("JwtSettings:RefreshTokenExpirationInDays");

        var newStoredToken = new ConsumerRefreshTokenEntity(
            storedToken.UserId,
            newHash,
            expiresInDays
        );
        
        storedToken.Revoke();
        
        await consumerRefreshTokenRepository.RotateAsync(storedToken, newStoredToken);
        
        return new LoginResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
        };
    }
}
