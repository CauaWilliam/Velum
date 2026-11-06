using FluentAssertions;
using Velum.Domain.Entities;

namespace Velum.Tests.Unit.Entities;

public class ConsumerEntityTests
{
    [Fact]
    public void Constructor_ShouldInitializeProperties_WhenParametersAreValid()
    {
        // Arrange
        const string name = "John Doe";
        const string email = "johndoe@gmail.com";
        const string passwordHash = "hashedPassword123";
        const Role role = Role.Consumer;

        // Act
        var consumer = new ConsumerEntity(name, email, passwordHash, role);

        // Assert
        consumer.Id.Should().NotBeNull();
        consumer.Id.Should().NotBe(Guid.Empty);
        consumer.Name.Should().Be(name);
        consumer.Email.Should().Be(email);
        consumer.PasswordHash.Should().Be(passwordHash);
        consumer.UserRole.Should().Be(role);
        consumer.CreatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(2));
        consumer.UpdatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(2));
        consumer.Caregivers.Should().NotBeNull().And.BeEmpty();
        consumer.Patients.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public void Constructor_ShouldInitializeEmptyProperties_WhenUsingParameterlessConstructor()
    {
        // Act
        var consumer = new ConsumerEntity();

        // Assert
        consumer.Id.Should().BeNull();
        consumer.Name.Should().BeNull();
        consumer.Email.Should().BeNull();
        consumer.PasswordHash.Should().BeNull();
        consumer.CreatedAt.Should().BeNull();
        consumer.UpdatedAt.Should().BeNull();
        consumer.UserRole.Should().BeNull();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Constructor_ShouldThrowArgumentException_WhenNameIsNullOrEmpty(string? invalidName)
    {
        // Act
        var act = () => new ConsumerEntity(invalidName!, "valid@email.com", "validHash", Role.Consumer);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*O nome é obrigatorio*")
            .WithParameterName("name");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Constructor_ShouldThrowArgumentException_WhenEmailIsNullOrEmpty(string? invalidEmail)
    {
        // Act
        var act = () => new ConsumerEntity("Valid Name", invalidEmail!, "validHash", Role.Consumer);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*O email é obrigatorio*")
            .WithParameterName("email");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Constructor_ShouldThrowArgumentException_WhenPasswordHashIsNullOrEmpty(string? invalidPasswordHash)
    {
        // Act
        var act = () => new ConsumerEntity("Valid Name", "valid@email.com", invalidPasswordHash!, Role.Consumer);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*A senha é obrigatoria*")
            .WithParameterName("passwordHash");
    }

    [Fact]
    public void Update_ShouldUpdateUpdatedAtTimestamp()
    {
        // Arrange
        var consumer = new ConsumerEntity("Name", "email@test.com", "hash", Role.Consumer);
        var initialUpdatedAt = consumer.UpdatedAt;

        // Act
        var updated = consumer.Update();

        // Assert
        updated.Should().NotBeNull();
        consumer.UpdatedAt.Should().Be(updated);
        consumer.UpdatedAt.Should().BeOnOrAfter(initialUpdatedAt!.Value);
    }
}
