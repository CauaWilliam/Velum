using FluentValidation;
using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces;
using Velum.Application.Interfaces.UseCases.Users;
using Velum.Application.UseCase.Caregiver.dto.Create;
using Velum.Domain.Entities;
using Velum.Domain.Interfaces;
using Velum.Domain.Interfaces.Repository;

namespace Velum.Application.UseCase.Caregiver;

public class CreateCaregiverUseCase (
    IValidator<CreateCaregiverDto> _validator,
    ICaregiverRepository _repository,
    IPasswordHasher _passwordHasher
    ) : ICreateCaregiverUseCase
{
    public async Task<Guid> HandleAsync(CreateCaregiverDto data, string role, Guid userId)
    {
        var validatorResult = await _validator.ValidateAsync(data);
        if (!validatorResult.IsValid) throw new ValidationException(validatorResult.Errors);

        var userExists = await _repository.FindByEmailAsync(data.Email);
        if (userExists != null) throw new EmailAlreadyExists();

        if(string.IsNullOrEmpty(userId.ToString())) throw new UnauthorizedAccessException();
        
        var passwordHash = _passwordHasher.HashPassword(data.ConfirmedPassword);
        if (!Enum.TryParse<Role>(role, out Role roleEnum) || roleEnum != Role.Caregiver) throw new RoleInvalid(role);
        
        var response = new CaregiverEntity(data.Name, data.Email, userId, passwordHash, roleEnum);
        
        return await _repository.CreateAsync(response);
    }
}