using FluentValidation;
using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces.UseCases.Users;
using Velum.Application.UseCase.Consumer.dto.create;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Application.UseCase.User;

public class CreateConsumerUseCase(
    IConsumerRepository consumerRepository,
    IValidator<CreateConsumerDto> _validator,
    IPasswordHasher _passwordHasher
) : ICreateConsumerUseCase
{
    public async Task<Guid> HandleAsync(CreateConsumerDto data, string role)
    {
        var validateReuslt = await _validator.ValidateAsync(data);
        if (!validateReuslt.IsValid) throw new ValidationException(validateReuslt.Errors);
        
        var userExist = await consumerRepository.FindByEmailAsync(data.Email);
        if (userExist != null) throw new EmailAlreadyExists();
    
        var passwordHash = _passwordHasher.HashPassword(data.ConfirmedPassword);
        if (!Enum.TryParse<Role>(role, out Role roleEnum) || roleEnum != Role.Consumer) throw new RoleInvalid(role);
            
        ConsumerEntity response = new ConsumerEntity(data.Name, data.Email, passwordHash, roleEnum);
        
        return await consumerRepository.CreateAsync(response);
    }
}



