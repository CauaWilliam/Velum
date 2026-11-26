using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Velum.Application.Interfaces.UseCases.Auth;
using Velum.Application.Interfaces.UseCases.Caregiver;
using Velum.Application.Interfaces.UseCases.Commitment;
using Velum.Application.Interfaces.UseCases.Medication;
using Velum.Application.Interfaces.UseCases.Patient;
using Velum.Application.Interfaces.UseCases.Users;
using Velum.Application.UseCase.Auth.Login;
using Velum.Application.UseCase.Auth.Login.dto;
using Velum.Application.UseCase.Auth.Refresh;
using Velum.Application.UseCase.Auth.Refresh.dto;
using Velum.Application.UseCase.Caregiver;
using Velum.Application.UseCase.Caregiver.dto.Create;
using Velum.Application.UseCase.User;
using Velum.Application.UseCase.Consumer.dto.create;
using Velum.Application.UseCase.Patient.Create.dto;
using Velum.Application.UseCases.Auth.Logout;
using Velum.Application.UseCases.Auth.Logout.dto;
using Velum.Application.UseCases.Commitment;
using Velum.Application.UseCases.Commitment.dto.Create;
using Velum.Application.UseCases.Medication;
using Velum.Application.UseCases.Medication.dto.Create;
using Velum.Application.UseCases.Patient;
using Velum.Application.UseCases.Patient.Create;
using Velum.Application.UseCases.Patient.dto.SetCaregiver;

namespace Velum.Application;

public static class ApplicationModule
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(ApplicationModule).Assembly;
        
        services.AddValidatorsFromAssembly(assembly);
        services.Scan(scan => scan
            .FromAssemblies(assembly)
            .AddClasses(c => c.Where(type => type.Name.EndsWith("UseCase")))
            .AsImplementedInterfaces()
            .WithScopedLifetime()
        );
        /*
        services.AddScoped<ICreateConsumerUseCase, CreateConsumerUseCase>();
        services.AddScoped<IValidator<CreateConsumerDto>, CreateConsumerDtoValidator>();
        services.AddScoped<ICreateCaregiverUseCase, CreateCaregiverUseCase>();
        services.AddScoped<IValidator<CreateCaregiverDto>, CreateCaregiverDtoValidator>();
        services.AddScoped<IValidator<LoginDto>, LoginDtoValidator>();
        services.AddScoped<IConsumerLoginUseCase, ConsumerLoginUseCase>();
        services.AddScoped<ICaregiverLoginUseCase, CaregiverLoginUseCase>();
        services.AddScoped<IConsumerRefreshTokenUseCase, ConsumerRefreshTokenUseCase>();
        services.AddScoped<ICaregiverRefreshTokenUseCase, CaregiverRefreshTokenUseCase>();
        services.AddScoped<IValidator<RefreshTokenDto>, RefreshTokenDtoValidator>();
        services.AddScoped<ICreatePatientUseCase, CreatePatientUseCase>();
        services.AddScoped<IValidator<CreatePatientDto>, CreatePatientDtoValidator>();
        services.AddScoped<ISetCaregiverUseCase, SetCaregiverUseCase>();
        services.AddScoped<IValidator<SetCaregiverDto>, SetCaregiverDtoValidator>();
        services.AddScoped<ILogoutUseCase, LogoutUseCase>();
        services.AddScoped<IValidator<LogoutDto>, LogoutDtoValidator>();
        services.AddScoped<ICreateMedicationUseCase, CreateMedicationUseCase>();
        services.AddScoped<IValidator<CreateMedicationDto>, CreateMedicationDtoValidator>();
        services.AddScoped<ICreateCommitmentUseCase, CreateCommitmentUseCase>();
        services.AddScoped<IValidator<CreateCommitmentDto>, CreateCommitmentDtoValidator>();
        services.AddScoped<IGetAllPatientUseCase, GetAllPatientUseCase>();
        services.AddScoped<IGetPatientByIdUseCase, GetPatientByIdUseCase>();
        services.AddScoped<IGetAllCaregiverUseCase, GetAllCaregiverUseCase>();
        services.AddScoped<IGetCaregiverByIdUseCase, GetCaregiverByIdUseCase>();
        services.AddScoped<IGetCaregiverPatientsUseCase, GetCaregiverPatientsUseCase>();
        services.AddScoped<IGetMedicationsByPatientUseCase, GetMedicationsByPatientUseCase>();
        services.AddScoped<IGetMedicationByIdUseCase, GetMedicationByIdUseCase>();
        */
        return services;
    }
}
