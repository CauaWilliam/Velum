using Velum.Domain.Interfaces;

namespace Velum.Domain.Entities;

public class CaregiverEntity : IUser
{
    public Guid? Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public Guid ConsumerId { get; set; }
    public ConsumerEntity Consumer { get; set; } = null;
    public string PasswordHash { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public Role? UserRole { get; set; } 
    public ICollection<PatientEntity> Patients { get; private set; } = new List<PatientEntity>();
    
    public CaregiverEntity(){}

    public CaregiverEntity(string name, string email, Guid consumerId, string passwordHash, Role role)
    {
        Id = Guid.NewGuid();
        Name = name;
        Email = email;
        ConsumerId = consumerId;
        PasswordHash = passwordHash;
        UserRole = role;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public DateTimeOffset? Update()
    {
        return UpdatedAt = DateTimeOffset.UtcNow;
    }
}