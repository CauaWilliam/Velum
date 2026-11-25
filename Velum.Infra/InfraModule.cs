using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Velum.Application.Interfaces;
using Velum.Domain.Interfaces;
using Velum.Domain.Interfaces.Repository;
using Velum.Infra.DataBase;
using Velum.Infra.Identity;
using Velum.Infra.Repository;

namespace Velum.Infra;

public static class InfraModule
{
    public static IServiceCollection AddInfra(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<AppDbContext>(p => p.UseNpgsql(connectionString));
        services.AddScoped<IConsumerRepository, ConsumerRepository>();
        services.AddSingleton<IPasswordHasher, Argon2Hasher>();
        services.AddScoped<ICaregiverRepository, CaregiverRepository>();
        services.AddScoped<ITokenHelper, TokenHelpers>();
        services.AddScoped<IConsumerRefreshTokenRepository, ConsumerRefreshTokenRepository>();
        services.AddScoped<ITokenManager, TokenManager>();
        services.AddScoped<ICaregiverRefreshTokenRepository, CaregiverRefreshTokenRepository>();
        services.AddScoped<IPatientRepository, PatientRepository>();
        services.AddScoped<IMedicationRepository, MedicationRepository>();
        services.AddScoped<ICommitmentRepository, CommitmentRepository>();
        return services;
    }
}
