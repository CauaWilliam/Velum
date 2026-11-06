using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Configuration;
using Moq;
using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces;
using Velum.Application.Interfaces.UseCases.Auth;
using Velum.Application.UseCase.Auth.Login;
using Velum.Application.UseCase.Auth.Login.dto;
using Velum.Application.UseCase.Auth.Refresh;
using Velum.Application.UseCase.Auth.Refresh.dto;
using Velum.Application.UseCase.Consumer.dto.create;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Tests.UseCase;


public class AuthUseCaseTests
{
    [Fact]
    public async Task LoginAsync_ShouldReturnAcessTokenAndRefreshToken_WhenAllParamsAreValid()
    {
        var inMemorySettings = new Dictionary<string, string>
        {
            { "JwtSettings:RefreshTokenExpirationInDays", "7" },
            { "JwtSettings:Key", "minhaChaveSuperSecreta" },
            { "JwtSettings:Issuer", "MeuIssuer" },
            { "JwtSettings:Audience", "MeuAudience" },
            { "JwtSettings:AccessTokenExpirationInMinutes", "60" }
        };
        
        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(inMemorySettings).Build();
        
        //Arrange
        var dto = new LoginDto {Email = "caua@gmail.com",Password = "123456"};
        
        var validatorMock = new Mock<IValidator<LoginDto>>();
        validatorMock.Setup(v => v.ValidateAsync(dto, default))
            .ReturnsAsync(new ValidationResult());

        var userRepoMock = new Mock<IConsumerRepository>();
        var usuario = new ConsumerEntity
        {
            Id = new Guid(),
            Name = "Usuario Teste",
            Email = dto.Email,
            PasswordHash = "hash",
            UserRole = Role.Caregiver,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        
        userRepoMock.Setup(u => u.FindByEmailAsync(dto.Email))
            .ReturnsAsync(usuario);

        var tokenManagerMock = new Mock<ITokenManager>();
        tokenManagerMock.Setup(t => t.GenerateToken(usuario)).Returns("acessTokenMock");
        tokenManagerMock.Setup(t => t.GenerateRefreshToken()).Returns("refreshTokenMock");
        tokenManagerMock.Setup(t => t.HashToken("refreshTokenMock")).Returns("hashedRefreshToken");

        var passwordHasherMock = new Mock<IPasswordHasher>();
        passwordHasherMock.Setup(h => h.VerifyHashedPassword(dto.Password, usuario.PasswordHash))
            .Returns(true);
        
        var refreshTokenRepositoryMock = new Mock<IConsumerRefreshTokenRepository>();
        refreshTokenRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<ConsumerRefreshTokenEntity>()))
            .Returns(Task.CompletedTask);

        IConsumerLoginUseCase consumerLoginUseCase = new ConsumerLoginUseCase(
            userRepoMock.Object,
            validatorMock.Object,
            tokenManagerMock.Object,
            passwordHasherMock.Object,
            configuration,
            refreshTokenRepositoryMock.Object
        );
        
        //Act
        var result = await consumerLoginUseCase.LoginAsync(dto);
        
        //Assert
        Assert.Equal("acessTokenMock", result.acessToken);
        Assert.Equal("refreshTokenMock", result.refreshToken);
        userRepoMock.Verify(u => u.FindByEmailAsync(dto.Email), Times.Once);
        validatorMock.Verify(v => v.ValidateAsync(dto, default), Times.Once);
        tokenManagerMock.Verify(t => t.GenerateToken(usuario), Times.Once);
        tokenManagerMock.Verify(t => t.GenerateRefreshToken(), Times.Once);
        passwordHasherMock.Verify(h => h.VerifyHashedPassword(dto.Password, usuario.PasswordHash), Times.Once);
        refreshTokenRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<ConsumerRefreshTokenEntity>()), Times.Once);
    }

    [Fact]
    public async Task RefreshToken_ShouldValidateAndReturnNewsAcessTokenAndRefreshToken_WhenCurrentRefreshTokenIsValid()
    {
        var inMemorySettings = new Dictionary<string, string>
        {
            { "JwtSettings:RefreshTokenExpirationInDays", "7" },
            { "JwtSettings:Key", "minhaChaveSuperSecreta" },
            { "JwtSettings:Issuer", "MeuIssuer" },
            { "JwtSettings:Audience", "MeuAudience" },
            { "JwtSettings:AccessTokenExpirationInMinutes", "60" }
        };
        
        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(inMemorySettings).Build();
        
        //Arrange
        var dto = new RefreshTokenDto
        {
            RefreshToken = "15263145576789104050"
        };
        
        var validatorMock = new Mock<IValidator<RefreshTokenDto>>();
        validatorMock.Setup(v => v.ValidateAsync(dto, default))
            .ReturnsAsync(new ValidationResult());

        var userDto = new CreateConsumerDto
        {
            Name = "UserTeste",
            Email = "teste@gmail.com",
            Password = "123456",
            ConfirmedPassword = "123456"
        };
        var userRepositoryMock = new Mock<IConsumerRepository>();
        var user = new ConsumerEntity(userDto.Name, userDto.Email, userDto.Password, Role.Caregiver);
        userRepositoryMock.Setup(u => u.FindByEmailAsync(userDto.Email))
            .ReturnsAsync(user);
        
        var tokenManagerMock = new Mock<ITokenManager>();
        tokenManagerMock.Setup(t => t.GenerateToken(user)).Returns("acessTokenMock");
        tokenManagerMock.Setup(t => t.GenerateRefreshToken()).Returns("refreshTokenMock");
        tokenManagerMock.Setup(t => t.HashToken("refreshTokenMock")).Returns("hashedRefreshToken");

        tokenManagerMock.Setup(t => t.HashToken(dto.RefreshToken)).Returns("storedHashedRefreshToken");
        
        var refreshToken = new ConsumerRefreshTokenEntity(user.Id ?? Guid.Empty, "hashedRefreshToken", 7);
        refreshToken.Revoke();
        var refreshTokenRepositoryMock = new Mock<IConsumerRefreshTokenRepository>();
        refreshTokenRepositoryMock.Setup(r => r.CreateAsync(refreshToken)).Returns(Task.CompletedTask);
        refreshTokenRepositoryMock.Setup(r => r.FindByHashAsync("storedHashedRefreshToken"))
            .ReturnsAsync(refreshToken);
        
        refreshTokenRepositoryMock.Setup(r => r.RotateAsync(It.IsAny<ConsumerRefreshTokenEntity>(), It.IsAny<ConsumerRefreshTokenEntity>()))
            .Returns(Task.CompletedTask);
        
        userRepositoryMock.Setup(u => u.FindByIdAsync(refreshToken.UserId))
            .ReturnsAsync(user);

        IConsumerRefreshTokenUseCase consumerRefreshTokenUseCase = new ConsumerRefreshTokenUseCase(
            tokenManagerMock.Object,
            userRepositoryMock.Object,
            configuration,
            refreshTokenRepositoryMock.Object,
            validatorMock.Object
        );
        
        //Act
        var result = await consumerRefreshTokenUseCase.RefreshAsync(dto);
        
        //Assert
        Assert.Equal("acessTokenMock", result.acessToken);
        Assert.Equal("refreshTokenMock", result.refreshToken);
        tokenManagerMock.Verify(t => t.GenerateToken(user), Times.Once);
        tokenManagerMock.Verify(t => t.GenerateRefreshToken(), Times.Once);
        userRepositoryMock.Verify(u => u.FindByIdAsync(user.Id ?? Guid.Empty), Times.Once);
        refreshTokenRepositoryMock.Verify(r => r.RotateAsync(It.IsAny<ConsumerRefreshTokenEntity>(), It.IsAny<ConsumerRefreshTokenEntity>()), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_ShouldThrowUnauthorized_WhenEmailIsInvalid()
    {
        var inMemorySettings = new Dictionary<string, string>
        {
            { "JwtSettings:RefreshTokenExpirationInDays", "7" },
            { "JwtSettings:Key", "minhaChaveSuperSecreta" },
            { "JwtSettings:Issuer", "MeuIssuer" },
            { "JwtSettings:Audience", "MeuAudience" },
            { "JwtSettings:AccessTokenExpirationInMinutes", "60" }
        };
        
        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(inMemorySettings).Build();

        var loginDto = new LoginDto
        {
            Email = "teste@gmail.com",
            Password = "123456"
        };
        
        var validatorMock = new Mock<IValidator<LoginDto>>();
        validatorMock.Setup(v => v.ValidateAsync(loginDto, default))
            .ReturnsAsync(new FluentValidation.Results.ValidationResult());
        
        var userRepositoryMock = new Mock<IConsumerRepository>();
        userRepositoryMock.Setup(u => u.FindByEmailAsync(loginDto.Email))
            .ReturnsAsync((ConsumerEntity)null);
        
        var tokenManagerMock = new Mock<ITokenManager>();
        var passwordHasherMock = new Mock<IPasswordHasher>();
        var refreshTokenRepositoryMock = new Mock<IConsumerRefreshTokenRepository>();

        IConsumerLoginUseCase consumerLoginUseCase = new ConsumerLoginUseCase(
            userRepositoryMock.Object,
            validatorMock.Object,
            tokenManagerMock.Object,
            passwordHasherMock.Object,
            configuration,
            refreshTokenRepositoryMock.Object
        );
        
        await Assert.ThrowsAsync<CredentialsAreInvalid>(() => consumerLoginUseCase.LoginAsync(loginDto));
    }

    [Fact]
    public async Task LoginAsync_ShouldThrowUnauthorized_WhenPasswordIsInvalid()
    {
        var inMemorySettings = new Dictionary<string, string>
        {
            { "JwtSettings:RefreshTokenExpirationInDays", "7" },
            { "JwtSettings:Key", "minhaChaveSuperSecreta" },
            { "JwtSettings:Issuer", "MeuIssuer" },
            { "JwtSettings:Audience", "MeuAudience" },
            { "JwtSettings:AccessTokenExpirationInMinutes", "60" }
        };
        
        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(inMemorySettings).Build();
        
        
        var dto = new LoginDto{Email = "teste@gmail.com", Password = "123456"};
        var validatorMock = new Mock<IValidator<LoginDto>>();
        validatorMock.Setup(v => v.ValidateAsync(dto, default))
            .ReturnsAsync(new FluentValidation.Results.ValidationResult());
        
        var userRepositoryMock = new Mock<IConsumerRepository>();
        var user = new ConsumerEntity("Cauã", dto.Email, "hash", Role.Consumer);
        userRepositoryMock.Setup(u => u.FindByEmailAsync(dto.Email))
            .ReturnsAsync(user);
        
        var passwordHasherMock = new Mock<IPasswordHasher>();
        passwordHasherMock.Setup(h => h.VerifyHashedPassword(dto.Password, user.PasswordHash))
            .Returns(false);
        
        var refreshTokenRepositoryMock = new Mock<IConsumerRefreshTokenRepository>();
        var tokenManagerMock = new Mock<ITokenManager>();

        IConsumerLoginUseCase consumerLoginUseCase = new ConsumerLoginUseCase(
            userRepositoryMock.Object,
            validatorMock.Object,
            tokenManagerMock.Object,
            passwordHasherMock.Object,
            configuration,
            refreshTokenRepositoryMock.Object
        );
        
        await Assert.ThrowsAsync<CredentialsAreInvalid>(() => consumerLoginUseCase.LoginAsync(dto));
    }

}
