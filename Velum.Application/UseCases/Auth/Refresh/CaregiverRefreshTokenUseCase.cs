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

public class CaregiverRefreshTokenUseCase(
    IValidator<RefreshTokenDto> _validator,
    ITokenManager _tokenManager,
    ICaregiverRefreshTokenRepository _caregiverRefreshTokenRepository,
    ICaregiverRepository _caregiverRepository,
    IConfiguration _configuration
) 
    : ICaregiverRefreshTokenUseCase
{
    public async Task<LoginResponseDto> RefreshAsync(RefreshTokenDto data)
    {
        var validateResult = await _validator.ValidateAsync(data);
        if (!validateResult.IsValid) throw new ValidationException(validateResult.Errors);
        
        var currentHash = _tokenManager.HashToken(data.RefreshToken);
        var storedToken = await _caregiverRefreshTokenRepository.FindByHashAsync(currentHash);

        if (storedToken is null || !storedToken.IsValid()) throw new RefreshTokenIsInvalid();
        
        var caregiverId =  storedToken.CaregiverId;
        var user = await _caregiverRepository.FindByIdAsync(storedToken.CaregiverId);
        if (user is null) throw new RefreshTokenIsInvalid();

        var refreshToken = _tokenManager.GenerateRefreshToken();
        var newHash = _tokenManager.HashToken(refreshToken);
        var acessToken = _tokenManager.GenerateToken(user);
        
        var expiresInDays = _configuration.GetValue<int>("JwtSettings:RefreshTokenExpirationInDays");

        var newStoredToken = new CaregiverRefreshTokenEntity(
            user.Id ?? Guid.Empty, 
            newHash, 
            expiresInDays
        );
        storedToken.Revoke();

        await _caregiverRefreshTokenRepository.RotateAsync(storedToken, newStoredToken);

        return new LoginResponseDto()
        {
            acessToken = acessToken,
            refreshToken = refreshToken,
        };
    }
}