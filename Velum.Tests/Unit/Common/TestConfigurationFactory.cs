using Microsoft.Extensions.Configuration;

namespace Velum.Tests.Unit.Common;

public static class TestConfigurationFactory
{
    public static IConfiguration Create(int refreshTokenExpirationInDays = 7, int accessTokenExpirationInMinutes = 60)
    {
        var inMemorySettings = new Dictionary<string, string?>
        {
            { "JwtSettings:RefreshTokenExpirationInDays", refreshTokenExpirationInDays.ToString() },
            { "JwtSettings:Key", "super_secret_test_jwt_key_123456789" },
            { "JwtSettings:Issuer", "VelumTestIssuer" },
            { "JwtSettings:Audience", "VelumTestAudience" },
            { "JwtSettings:AccessTokenExpirationInMinutes", accessTokenExpirationInMinutes.ToString() }
        };

        return new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();
    }
}
