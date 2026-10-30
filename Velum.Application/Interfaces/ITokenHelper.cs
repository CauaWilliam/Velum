using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Velum.Application.Interfaces;

public interface ITokenHelper
{
    TokenValidationParameters GetTokenValidationParameters(IConfiguration configuration);
}