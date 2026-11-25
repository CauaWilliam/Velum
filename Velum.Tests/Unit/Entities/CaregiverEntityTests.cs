using FluentAssertions;
using Velum.Domain.Entities;

namespace Velum.Tests.Unit.Entities;

public class CaregiverEntityTests
{
    [Fact]
    public void Constructor_ShouldInitializeProperties_WhenParametersAreValid()
    {
        // Arrange
        const string expectedName = "Cuidador";
        const string expectedEmail = "cuidador@gmail.com";
        const string expectedPasswordHash = "hashedPassword123";
        var expectedConsumerId = Guid.NewGuid();
        const Role expectedRole = Role.Caregiver;

        // Act
        var caregiver = new CaregiverEntity(expectedName, expectedEmail, expectedConsumerId, expectedPasswordHash, expectedRole);

        // Assert
        caregiver.Id.Should().NotBeNull();
        caregiver.Id.Should().NotBe(Guid.Empty);
        caregiver.Name.Should().Be(expectedName);
        caregiver.Email.Should().Be(expectedEmail);
        caregiver.ConsumerId.Should().Be(expectedConsumerId);
        caregiver.PasswordHash.Should().Be(expectedPasswordHash);
        caregiver.UserRole.Should().Be(expectedRole);
        caregiver.CreatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(2));
        caregiver.UpdatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(2));
        caregiver.Patients.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public void Constructor_ShouldInitializeEmptyProperties_WhenUsingParameterlessConstructor()
    {
        // Act
        var caregiver = new CaregiverEntity();

        // Assert
        caregiver.Id.Should().BeNull();
        caregiver.Name.Should().BeNull();
        caregiver.Email.Should().BeNull();
        caregiver.PasswordHash.Should().BeNull();
        caregiver.CreatedAt.Should().BeNull();
        caregiver.UpdatedAt.Should().BeNull();
        caregiver.UserRole.Should().BeNull();
    }

    [Fact]
    public void Update_ShouldUpdateUpdatedAtProperty()
    {
        // Arrange
        var caregiver = new CaregiverEntity("Caregiver", "caregiver@test.com", Guid.NewGuid(), "hash", Role.Caregiver);
        var initialUpdatedAt = caregiver.UpdatedAt;

        // Act
        var updated = caregiver.Update();

        // Assert
        updated.Should().NotBeNull();
        caregiver.UpdatedAt.Should().Be(updated);
        caregiver.UpdatedAt.Should().BeOnOrAfter(initialUpdatedAt!.Value);
    }
}
