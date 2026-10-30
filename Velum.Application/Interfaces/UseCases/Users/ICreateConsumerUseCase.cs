using Velum.Application.UseCase.Consumer.dto.create;
using Velum.Application.UseCase.Consumer.dto.create;

namespace Velum.Application.Interfaces.UseCases.Users;

public interface ICreateConsumerUseCase
{
    public Task<Guid> HandleAsync(CreateConsumerDto data, string role);
}