using System.Text.Json.Serialization;
using Velum.Domain.Interfaces;

namespace Velum.Domain.Entities;

public class ConsumerEntity : IUser
{
    public Guid? Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public DateTimeOffset? CreatedAt { get;  set; }
    public DateTimeOffset? UpdatedAt { get;  set; }
    public Role? UserRole { get; set; } 
    
    public ICollection<CaregiverEntity> Caregivers { get; private set; } = new List<CaregiverEntity>();
    public ICollection<PatientEntity> Patients { get; private set; } = new List<PatientEntity>();

    public ConsumerEntity(){}
    
    public ConsumerEntity(string name, string email, string passwordHash,Role role)
    {
        if(string.IsNullOrEmpty(name)) throw new ArgumentException("O nome é obrigatorio", nameof(name));
        if(string.IsNullOrEmpty(email)) throw new ArgumentException("O email é obrigatorio", nameof(email));
        if(string.IsNullOrEmpty(passwordHash)) throw new ArgumentException("A senha é obrigatoria", nameof(passwordHash));

        Id = Guid.NewGuid();
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
        UserRole = role;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public DateTimeOffset? Update()
    {
        return UpdatedAt = DateTime.UtcNow;
    }
}

public enum Role
{
    Consumer,
    Caregiver
}

