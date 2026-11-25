using FluentValidation;
using Microsoft.Extensions.Configuration;
using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces;
using Velum.Application.Interfaces.UseCases.Auth;
using Velum.Application.UseCase.Auth.Login.dto;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Application.UseCase.Auth.Login;

public class ConsumerLoginUseCase(
    IConsumerRepository consumerRepository,
    IValidator<LoginDto> _validator,
    ITokenManager _tokenManager,
    IPasswordHasher _passwordHasher,
    IConfiguration _configuration,
    IConsumerRefreshTokenRepository consumerRefreshTokenRepository
) : IConsumerLoginUseCase
{
    public async Task<LoginResponseDto> LoginAsync(LoginDto data)
    {
        var validateResult = await _validator.ValidateAsync(data);
        if (!validateResult.IsValid) throw new ValidationException(validateResult.Errors);
        
        var userFound = await consumerRepository.FindByEmailAsync(data.Email);
        if (userFound == null) throw new CredentialsAreInvalid();

        var isPasswordValid = _passwordHasher.VerifyHashedPassword(data.Password, userFound.PasswordHash);
        if (!isPasswordValid) throw new CredentialsAreInvalid();
        
        var accessToken = _tokenManager.GenerateToken(userFound);
        var refreshToken = _tokenManager.GenerateRefreshToken();

        var refreshTokenHash = _tokenManager.HashToken(refreshToken);
        var expiresInDays = _configuration.GetValue<int>("JwtSettings:RefreshTokenExpirationInDays");

        var newStoredToken = new ConsumerRefreshTokenEntity(
            userFound.Id ?? Guid.Empty,
            refreshTokenHash,
            expiresInDays
        );
        
        await consumerRefreshTokenRepository.CreateAsync(newStoredToken);
        
        return new LoginResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken
        };
    }
}
