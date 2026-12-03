using FluentAssertions;
using Moq;
using Velum.Application.Functions.Errors;
using Velum.Application.UseCase.Caregiver;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Tests.Unit.UseCases.Caregiver;

public class DeleteCaregiverUseCaseTests
{
    private readonly Mock<ICaregiverRepository> _caregiverRepositoryMock = new();

    private DeleteCaregiverUseCase CreateSut()
    {
        return new DeleteCaregiverUseCase(_caregiverRepositoryMock.Object);
    }

    private static CaregiverEntity CreateCaregiver(Guid consumerId, Guid caregiverId)
    {
        return new CaregiverEntity("Cuidador", "cuidador@test.com", consumerId, "hash", Role.Caregiver)
        {
            Id = caregiverId
        };
    }

    [Fact]
    public async Task HandleAsync_ShouldDeleteCaregiver_WhenUserIsOwnerConsumer()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var caregiverId = Guid.NewGuid();
        var caregiver = CreateCaregiver(consumerId, caregiverId);

        _caregiverRepositoryMock
            .Setup(r => r.FindByIdAsync(caregiverId))
            .ReturnsAsync(caregiver);

        _caregiverRepositoryMock
            .Setup(r => r.DeleteAsync(caregiver))
            .Returns(Task.CompletedTask);

        var sut = CreateSut();

        // Act
        await sut.HandleAsync(caregiverId, consumerId);

        // Assert
        _caregiverRepositoryMock.Verify(r => r.FindByIdAsync(caregiverId), Times.Once);
        _caregiverRepositoryMock.Verify(r => r.DeleteAsync(caregiver), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowUserNotFound_WhenCaregiverDoesNotExist()
    {
        // Arrange
        var caregiverId = Guid.NewGuid();

        _caregiverRepositoryMock
            .Setup(r => r.FindByIdAsync(caregiverId))
            .ReturnsAsync((CaregiverEntity)null!);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(caregiverId, Guid.NewGuid());

        // Assert
        await act.Should().ThrowAsync<UserNotFound>();
        _caregiverRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<CaregiverEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowUserDontHavePermission_WhenCaregiverBelongsToAnotherConsumer()
    {
        // Arrange
        var ownerConsumerId = Guid.NewGuid();
        var otherConsumerId = Guid.NewGuid();
        var caregiverId = Guid.NewGuid();
        var caregiver = CreateCaregiver(ownerConsumerId, caregiverId);

        _caregiverRepositoryMock
            .Setup(r => r.FindByIdAsync(caregiverId))
            .ReturnsAsync(caregiver);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(caregiverId, otherConsumerId);

        // Assert
        await act.Should().ThrowAsync<UserDontHavePermission>();
        _caregiverRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<CaregiverEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowUserDontHavePermission_WhenCaregiverTriesToDeleteThemselves()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var caregiverId = Guid.NewGuid();
        var caregiver = CreateCaregiver(consumerId, caregiverId);

        _caregiverRepositoryMock
            .Setup(r => r.FindByIdAsync(caregiverId))
            .ReturnsAsync(caregiver);

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(caregiverId, caregiverId);

        // Assert
        await act.Should().ThrowAsync<UserDontHavePermission>();
        _caregiverRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<CaregiverEntity>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldPropagateException_WhenRepositoryFailsToDelete()
    {
        // Arrange
        var consumerId = Guid.NewGuid();
        var caregiverId = Guid.NewGuid();
        var caregiver = CreateCaregiver(consumerId, caregiverId);

        _caregiverRepositoryMock
            .Setup(r => r.FindByIdAsync(caregiverId))
            .ReturnsAsync(caregiver);

        _caregiverRepositoryMock
            .Setup(r => r.DeleteAsync(caregiver))
            .ThrowsAsync(new InvalidOperationException("Falha ao apagar"));

        var sut = CreateSut();

        // Act
        var act = () => sut.HandleAsync(caregiverId, consumerId);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("Falha ao apagar");
    }
}
