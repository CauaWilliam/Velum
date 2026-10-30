using Velum.Domain.Entities;
using Velum.Domain.Interfaces;

namespace Velum.Application.Interfaces;

public interface ITokenManager
{
    string GenerateToken(IUser user);
    
    string GenerateRefreshToken();
    
    
    string HashToken(string token);
}