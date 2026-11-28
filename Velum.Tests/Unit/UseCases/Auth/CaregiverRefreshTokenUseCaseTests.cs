using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Configuration;
using Moq;
using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces;
using Velum.Application.UseCase.Auth.Refresh;
using Velum.Application.UseCase.Auth.Refresh.dto;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces;
using Velum.Domain.Interfaces.Repository;
using Velum.Tests.Unit.Common;

namespace Velum.Tests.Unit.UseCases.Auth;

public class CaregiverRefreshTokenUseCaseTests
{
    private readonly Mock<IValidator<RefreshTokenDto>> _validatorMock = new();
    private readonly Mock<ITokenManager> _tokenManagerMock = new();
    private readonly Mock<ICaregiverRefreshTokenRepository> _caregiverRefreshTokenRepositoryMock = new();
    private readonly Mock<ICaregiverRepository> _caregiverRepositoryMock = new();
    private readonly IConfiguration _configuration = TestConfigurationFactory.Create();

    private CaregiverRefreshTokenUseCase CreateSut()
    {
        return new CaregiverRefreshTokenUseCase(
            _validatorMock.Object,
            _tokenManagerMock.Object,
            _caregiverRefreshTokenRepositoryMock.Object,
            _caregiverRepositoryMock.Object,
            _configuration
        );
    }

    [Fact]
    public async Task RefreshAsync_ShouldReturnNewTokens_WhenCurrentTokenIsValid()
    {
        // Arrange
        var dto = new RefreshTokenDto { RefreshToken = "valid_caregiver_refresh_token" };
        const string currentHash = "hashed_caregiver_token";

        var caregiver = new CaregiverEntity("Caregiver", "caregiver@example.com", Guid.NewGuid(), "hash", Role.Caregiver);
        var storedToken = new CaregiverRefreshTokenEntity(caregiver.Id, currentHash, 7);

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _tokenManagerMock
            .Setup(t => t.HashToken(dto.RefreshToken))
            .Returns(currentHash);

        _caregiverRefreshTokenRepositoryMock
            .Setup(r => r.FindByHashAsync(currentHash))
            .ReturnsAsync(storedToken);

        _caregiverRepositoryMock
            .Setup(r => r.FindByIdAsync(storedToken.CaregiverId))
            .ReturnsAsync(caregiver);

        _tokenManagerMock
            .Setup(t => t.GenerateRefreshToken())
            .Returns("new_caregiver_refresh_token");

        _tokenManagerMock
            .Setup(t => t.HashToken("new_caregiver_refresh_token"))
            .Returns("new_caregiver_hashed_token");

        _tokenManagerMock
            .Setup(t => t.GenerateToken(caregiver))
            .Returns("new_caregiver_access_token");

        _caregiverRefreshTokenRepositoryMock
            .Setup(r => r.TryConsumeAsync(currentHash, It.IsAny<CaregiverRefreshTokenEntity>()))
            .Returns(Task.CompletedTask);

        var sut = CreateSut();

        // Act
        var result = await sut.RefreshAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.AccessToken.Should().Be("new_caregiver_access_token");
        result.RefreshToken.Should().Be("new_caregiver_refresh_token");

        _caregiverRefreshTokenRepositoryMock.Verify(r => r.TryConsumeAsync(
            currentHash,
            It.Is<CaregiverRefreshTokenEntity>(t => t.CaregiverId == caregiver.Id && t.TokenHash == "new_caregiver_hashed_token")
        ), Times.Once);
        _caregiverRefreshTokenRepositoryMock.Verify(r => r.RotateAsync(
            It.IsAny<CaregiverRefreshTokenEntity>(),
            It.IsAny<CaregiverRefreshTokenEntity>()
        ), Times.Never);
    }

    [Fact]
    public async Task RefreshAsync_ShouldThrowValidationException_WhenDtoIsInvalid()
    {
        // Arrange
        var dto = new RefreshTokenDto { RefreshToken = string.Empty };
        var validationFailures = new[] { new ValidationFailure("RefreshToken", "Token é obrigatório") };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(validationFailures));

        var sut = CreateSut();

        // Act
        var act = () => sut.RefreshAsync(dto);

        // Assert
        await act.Should().ThrowAsync<ValidationException>();
        _caregiverRefreshTokenRepositoryMock.Verify(r => r.FindByHashAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task RefreshAsync_ShouldThrowRefreshTokenIsInvalid_WhenStoredTokenNotFound()
    {
        // Arrange
        var dto = new RefreshTokenDto { RefreshToken = "unknown_token" };

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _tokenManagerMock
            .Setup(t => t.HashToken(dto.RefreshToken))
            .Returns("unknown_hash");

        _caregiverRefreshTokenRepositoryMock
            .Setup(r => r.FindByHashAsync("unknown_hash"))
            .ReturnsAsync((CaregiverRefreshTokenEntity)null!);

        var sut = CreateSut();

        // Act
        var act = () => sut.RefreshAsync(dto);

        // Assert
        await act.Should().ThrowAsync<RefreshTokenIsInvalid>();
        _caregiverRepositoryMock.Verify(r => r.FindByIdAsync(It.IsAny<Guid>()), Times.Never);
        _caregiverRefreshTokenRepositoryMock.Verify(r => r.TryConsumeAsync(It.IsAny<string>(), It.IsAny<CaregiverRefreshTokenEntity>()), Times.Never);
    }

    [Fact]
    public async Task RefreshAsync_ShouldThrowRefreshTokenIsInvalid_WhenStoredTokenIsRevoked()
    {
        // Arrange
        var dto = new RefreshTokenDto { RefreshToken = "revoked_token" };
        const string currentHash = "revoked_hash";

        var storedToken = new CaregiverRefreshTokenEntity(Guid.NewGuid(), currentHash, 7);
        storedToken.Revoke();

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _tokenManagerMock
            .Setup(t => t.HashToken(dto.RefreshToken))
            .Returns(currentHash);

        _caregiverRefreshTokenRepositoryMock
            .Setup(r => r.FindByHashAsync(currentHash))
            .ReturnsAsync(storedToken);

        var sut = CreateSut();

        // Act
        var act = () => sut.RefreshAsync(dto);

        // Assert
        await act.Should().ThrowAsync<RefreshTokenIsInvalid>();
        _caregiverRepositoryMock.Verify(r => r.FindByIdAsync(It.IsAny<Guid>()), Times.Never);
        _caregiverRefreshTokenRepositoryMock.Verify(r => r.TryConsumeAsync(It.IsAny<string>(), It.IsAny<CaregiverRefreshTokenEntity>()), Times.Never);
    }

    [Fact]
    public async Task RefreshAsync_ShouldThrowRefreshTokenIsInvalid_WhenCaregiverNotFound()
    {
        // Arrange
        var dto = new RefreshTokenDto { RefreshToken = "valid_token" };
        const string currentHash = "valid_hash";

        var storedToken = new CaregiverRefreshTokenEntity(Guid.NewGuid(), currentHash, 7);

        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _tokenManagerMock
            .Setup(t => t.HashToken(dto.RefreshToken))
            .Returns(currentHash);

        _caregiverRefreshTokenRepositoryMock
            .Setup(r => r.FindByHashAsync(currentHash))
            .ReturnsAsync(storedToken);

        _caregiverRepositoryMock
            .Setup(r => r.FindByIdAsync(storedToken.CaregiverId))
            .ReturnsAsync((CaregiverEntity)null!);

        var sut = CreateSut();

        // Act
        var act = () => sut.RefreshAsync(dto);

        // Assert
        await act.Should().ThrowAsync<RefreshTokenIsInvalid>();
        _caregiverRefreshTokenRepositoryMock.Verify(r => r.TryConsumeAsync(It.IsAny<string>(), It.IsAny<CaregiverRefreshTokenEntity>()), Times.Never);
    }

    [Fact]
    public async Task RefreshAsync_ShouldPropagateException_WhenTokenWasAlreadyConsumedByAnotherRequest()
    {
        // Arrange
        var dto = new RefreshTokenDto { RefreshToken = "valid_caregiver_refresh_token" };
        const string currentHash = "hashed_caregiver_token";

        var caregiver = new CaregiverEntity("Caregiver", "caregiver@example.com", Guid.NewGuid(), "hash", Role.Caregiver);
        var storedToken = new CaregiverRefreshTokenEntity(caregiver.Id, currentHash, 7);

        SetupRefreshFlowDependencies(dto, currentHash, storedToken, caregiver);

        _caregiverRefreshTokenRepositoryMock
            .Setup(r => r.FindByHashAsync(currentHash))
            .ReturnsAsync(storedToken);

        // A Infra lança sua própria exceção quando o update atômico afeta 0 linhas.
        // O projeto de testes não referencia a Infra, então uma exceção qualquer representa essa falha.
        _caregiverRefreshTokenRepositoryMock
            .Setup(r => r.TryConsumeAsync(currentHash, It.IsAny<CaregiverRefreshTokenEntity>()))
            .ThrowsAsync(new InvalidOperationException("Token already consumed"));

        var sut = CreateSut();

        // Act
        var act = () => sut.RefreshAsync(dto);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();
        _caregiverRefreshTokenRepositoryMock.Verify(r => r.TryConsumeAsync(currentHash, It.IsAny<CaregiverRefreshTokenEntity>()), Times.Once);
    }

    [Fact]
    public async Task RefreshAsync_ShouldAllowOnlyOneRequestToSucceed_WhenTwoRequestsUseTheSameTokenConcurrently()
    {
        // Arrange
        var dto = new RefreshTokenDto { RefreshToken = "valid_caregiver_refresh_token" };
        const string currentHash = "hashed_caregiver_token";

        var caregiver = new CaregiverEntity("Caregiver", "caregiver@example.com", Guid.NewGuid(), "hash", Role.Caregiver);
        var storedToken = new CaregiverRefreshTokenEntity(caregiver.Id, currentHash, 7);

        SetupRefreshFlowDependencies(dto, currentHash, storedToken, caregiver);

        // As duas requisições leem o token (ainda válido) antes de qualquer uma consumi-lo.
        // Isso reproduz a janela da corrida: a checagem em memória (IsValid) passa para as duas.
        var requestsThatReadTheToken = 0;
        var bothRequestsRead = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        _caregiverRefreshTokenRepositoryMock
            .Setup(r => r.FindByHashAsync(currentHash))
            .Returns(async () =>
            {
                if (Interlocked.Increment(ref requestsThatReadTheToken) == 2) bothRequestsRead.SetResult();
                await bothRequestsRead.Task.WaitAsync(TimeSpan.FromSeconds(5));
                return storedToken;
            });

        // Substituto do update atômico do banco: só a primeira chamada consome o token.
        var consumeCalls = 0;
        _caregiverRefreshTokenRepositoryMock
            .Setup(r => r.TryConsumeAsync(currentHash, It.IsAny<CaregiverRefreshTokenEntity>()))
            .Returns(() => Interlocked.Increment(ref consumeCalls) == 1
                ? Task.CompletedTask
                : Task.FromException(new InvalidOperationException("Token already consumed")));

        var sut = CreateSut();

        // Act
        var requests = new[] { sut.RefreshAsync(dto), sut.RefreshAsync(dto) };
        try
        {
            await Task.WhenAll(requests);
        }
        catch (InvalidOperationException)
        {
            // esperado: a requisição que perdeu a corrida falha
        }

        // Assert
        requests.Count(r => r.IsCompletedSuccessfully).Should().Be(1);
        requests.Count(r => r.IsFaulted).Should().Be(1);
        _caregiverRefreshTokenRepositoryMock.Verify(r => r.TryConsumeAsync(currentHash, It.IsAny<CaregiverRefreshTokenEntity>()), Times.Exactly(2));
    }

    private void SetupRefreshFlowDependencies(
        RefreshTokenDto dto,
        string currentHash,
        CaregiverRefreshTokenEntity storedToken,
        CaregiverEntity caregiver)
    {
        _validatorMock
            .Setup(v => v.ValidateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _tokenManagerMock
            .Setup(t => t.HashToken(dto.RefreshToken))
            .Returns(currentHash);

        _caregiverRepositoryMock
            .Setup(r => r.FindByIdAsync(storedToken.CaregiverId))
            .ReturnsAsync(caregiver);

        _tokenManagerMock
            .Setup(t => t.GenerateRefreshToken())
            .Returns("new_caregiver_refresh_token");

        _tokenManagerMock
            .Setup(t => t.HashToken("new_caregiver_refresh_token"))
            .Returns("new_caregiver_hashed_token");

        _tokenManagerMock
            .Setup(t => t.GenerateToken(caregiver))
            .Returns("new_caregiver_access_token");
    }
}
