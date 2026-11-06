using Velum.Domain.Entities;

namespace Velum.Tests.Entities;

public class CaregiverEntityTests
{
    [Fact]
    public void Constructor_ShouldReturnOneCaregiver_WithAllValidParams()
    {
        string expectedName = "Cuidador";
        string expectedEmail = "cuidador@gmail.com";
        string expectedPassowrdhash = "asdjasjdlasjkdjsAS@1356ASdsss";
        Guid expectedConsumerId = new Guid();
        Role expectedRole = Role.Caregiver;

        var user = new CaregiverEntity(expectedName, expectedEmail, expectedConsumerId, expectedPassowrdhash, expectedRole);
        
        Assert.Equal(expectedName, user.Name);
        Assert.Equal(expectedEmail, user.Email);
        Assert.Equal(expectedPassowrdhash, user.PasswordHash);
        Assert.Equal(expectedConsumerId, user.ConsumerId);
        Assert.Equal(expectedRole, user.UserRole);
    }
}