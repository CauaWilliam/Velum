using Velum.Domain.Entities;

namespace Velum.Domain.Interfaces;

public interface IUser
{
    Guid? Id { get; set; }
    string Name { get; set; }
    string PasswordHash { get; set; }
    Role? UserRole { get; set; }
}