using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Velum.Application.Interfaces.UseCases.Auth;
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
using Velum.Application.UseCase.Patient;
using Velum.Application.UseCase.Patient.dto;

namespace Velum.Application;

public static class ApplicationModule
{
    public static IServiceCollection AddAplication(this IServiceCollection services)
    {
        services.AddScoped<ICreateConsumerUseCase, CreateConsumerUseCase>();
        services.AddScoped<IValidator<CreateConsumerDto>,  CreateConsumerDtoValidator>();
        services.AddScoped<ICreateCaregiverUseCase, CreateCaregiverUseCase>();
        services.AddScoped<IValidator<CreateCaregiverDto>, CreateCaregiverDtoValidator>();
        services.AddScoped<IValidator<LoginDto>, LoginDtoValidator>();
        services.AddScoped<IConsumerLoginUseCase, ConsumerLoginUseCase>();
        services.AddScoped<ICaregiverLoginUseCase, CaregiverLoginUseCase>();
        services.AddScoped<IConsumerRefreshTokenUseCase, ConsumerRefreshTokenUseCase>();
        services.AddScoped<ICaregiverRefreshTokenUseCase, CaregiverConsumerRefreshTokenUseCase>();
        services.AddScoped<IValidator<RefreshTokenDto>, RefreshTokenDtoValidator>();
        services.AddScoped<ICreatePatientUseCase, CreateCreatePatientUseCase>();
        services.AddScoped<IValidator<CreatePatientDto>, CreatePatientDtoValidator>();
        return services;
    }
}