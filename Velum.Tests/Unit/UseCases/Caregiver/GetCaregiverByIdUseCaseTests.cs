using FluentAssertions;
using Moq;
using Velum.Application.Functions.Errors;
using Velum.Application.UseCase.Caregiver;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Tests.Unit.UseCases.Caregiver;

public class GetCaregiverByIdUseCaseTests
{
    private readonly Mock<ICaregiverRepository> _caregiverRepositoryMock = new();
    private readonly Mock<IConsumerRepository> _consumerRepositoryMock = new();

    private GetCaregiverByIdUseCase CreateSut()
    {
        return new GetCaregiverByIdUseCase(
            _caregiverRepositoryMock.Object,
            _consumerRepositoryMock.Object
        );
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnCaregiver_WhenUserIsOwnerConsumer()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var caregiverId = Guid.NewGuid();
        var caregiver = new CaregiverEntity("Cuidador Teste", "cuidador@test.com", consumerId, "hash", Role.Caregiver)
        {
            Id = caregiverId
        };
        var consumer = new ConsumerEntity("Consumidor Teste", "consumer@test.com", "hash", Role.Consumer);

        _caregiverRepositoryMock
            .Setup(r => r.FindByIdAsync(caregiverId))
            .ReturnsAsync(caregiver);

        _consumerRepositoryMock
            .Setup(r => r.FindByIdAsync(consumerId))
            .ReturnsAsync(consumer);

        var sut = CreateSut();

        // Act
        var result = await sut.GetByIdAsync(caregiverId, consumerId);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(caregiverId);
        result.Name.Should().Be("Cuidador Teste");
        result.Email.Should().Be("cuidador@test.com");
        result.ConsumerId.Should().Be(consumerId);
        result.ConsumerName.Should().Be("Consumidor Teste");

        _caregiverRepositoryMock.Verify(r => r.FindByIdAsync(caregiverId), Times.Once);
        _consumerRepositoryMock.Verify(r => r.FindByIdAsync(consumerId), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnCaregiver_WhenUserIsSelf()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var caregiverId = Guid.NewGuid();
        var caregiver = new CaregiverEntity("Cuidador Teste", "cuidador@test.com", consumerId, "hash", Role.Caregiver)
        {
            Id = caregiverId
        };
        var consumer = new ConsumerEntity("Consumidor Teste", "consumer@test.com", "hash", Role.Consumer);

        _caregiverRepositoryMock
            .Setup(r => r.FindByIdAsync(caregiverId))
            .ReturnsAsync(caregiver);

        _consumerRepositoryMock
            .Setup(r => r.FindByIdAsync(consumerId))
            .ReturnsAsync(consumer);

        var sut = CreateSut();

        // Act
        var result = await sut.GetByIdAsync(caregiverId, caregiverId);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(caregiverId);
        result.Name.Should().Be("Cuidador Teste");
        result.Email.Should().Be("cuidador@test.com");

        _caregiverRepositoryMock.Verify(r => r.FindByIdAsync(caregiverId), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrowUserNotFound_WhenCaregiverDoesNotExist()
    {
        // Arrange
        var caregiverId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        _caregiverRepositoryMock
            .Setup(r => r.FindByIdAsync(caregiverId))
            .ReturnsAsync((CaregiverEntity)null!);

        var sut = CreateSut();

        // Act
        var act = () => sut.GetByIdAsync(caregiverId, userId);

        // Assert
        await act.Should().ThrowAsync<UserNotFound>();
        _caregiverRepositoryMock.Verify(r => r.FindByIdAsync(caregiverId), Times.Once);
        _consumerRepositoryMock.Verify(r => r.FindByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrowUserDontHavePermission_WhenUserIsNotOwnerNorSelf()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var caregiverId = Guid.NewGuid();
        var unauthorizedUserId = Guid.NewGuid();
        var caregiver = new CaregiverEntity("Cuidador Teste", "cuidador@test.com", consumerId, "hash", Role.Caregiver)
        {
            Id = caregiverId
        };

        _caregiverRepositoryMock
            .Setup(r => r.FindByIdAsync(caregiverId))
            .ReturnsAsync(caregiver);

        var sut = CreateSut();

        // Act
        var act = () => sut.GetByIdAsync(caregiverId, unauthorizedUserId);

        // Assert
        await act.Should().ThrowAsync<UserDontHavePermission>();
        _caregiverRepositoryMock.Verify(r => r.FindByIdAsync(caregiverId), Times.Once);
        _consumerRepositoryMock.Verify(r => r.FindByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnCaregiverWithNullConsumerName_WhenConsumerDoesNotExist()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var caregiverId = Guid.NewGuid();
        var caregiver = new CaregiverEntity("Cuidador Teste", "cuidador@test.com", consumerId, "hash", Role.Caregiver)
        {
            Id = caregiverId
        };

        _caregiverRepositoryMock
            .Setup(r => r.FindByIdAsync(caregiverId))
            .ReturnsAsync(caregiver);

        _consumerRepositoryMock
            .Setup(r => r.FindByIdAsync(consumerId))
            .ReturnsAsync((ConsumerEntity)null!);

        var sut = CreateSut();

        // Act
        var result = await sut.GetByIdAsync(caregiverId, consumerId);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(caregiverId);
        result.ConsumerName.Should().BeNull();
    }
}
