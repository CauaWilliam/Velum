using Microsoft.AspNetCore.Mvc;
using Velum.Application.Interfaces.UseCases.Users;
using Velum.Application.UseCase.Consumer.dto.create;
using Velum.Domain.Entities;

namespace Velum.Controllers.Consumer;

[Route("/api")]
[Tags("Consumer")]
[ApiController]
public class CreateConsumerController(ICreateConsumerUseCase createConsumerUseCase) : ControllerBase
{
    [HttpPost("create-consumer")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateUserAsync([FromBody] CreateConsumerDto data)
    {
        string role = Role.Consumer.ToString();
        var response = await createConsumerUseCase.HandleAsync(data, role);
        return Created(string.Empty, response);
    }
}