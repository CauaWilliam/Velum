using Velum.Domain.Entities;

namespace Velum.Tests.Entities;

public class ConsumerEntityTests
{
    [Fact]
    public void Constructor_WithValidParameters_InitializesUserProperties()
    {
        //Give all parameters
        // Arrange
        string expectedName = "John Doe";
        string expectedEmail = "johndoe@gmail.com";
        string expectedPasswordHash = "asdjasjdlasjkdjsAS@1356ASdsss";
        Role expectedRole = Role.Caregiver;
        
        // Act: 
        var user = new ConsumerEntity(expectedName, expectedEmail, expectedPasswordHash, expectedRole);
        
        // Assert
        Assert.Equal(expectedName, user.Name);
        Assert.Equal(expectedEmail, user.Email);
        Assert.Equal(expectedPasswordHash, user.PasswordHash);
        Assert.Equal(expectedRole, user.UserRole);
    }

    [Fact]
    public void Constructor_WithoutParameters_UserPropertiesMustBeEmpty()
    {
        // Act
        var user = new ConsumerEntity();
        
        // Assert
        Assert.Null(user.Id);
        Assert.Null(user.Name);
        Assert.Null(user.Email);
        Assert.Null(user.PasswordHash);
        Assert.Null(user.CreatedAt);
        Assert.Null(user.UpdatedAt);
        Assert.Null(user.UserRole);
    }
}