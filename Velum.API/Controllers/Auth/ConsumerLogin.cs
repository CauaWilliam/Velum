using Microsoft.AspNetCore.Mvc;
using Velum.Application.Interfaces.UseCases.Auth;
using Velum.Application.UseCase.Auth.Login;
using Velum.Application.UseCase.Auth.Login.dto;

namespace Velum.Controllers.Auth;

[Route("/api")]
[Tags("consumer-authentication")]
[ApiController]
public class ConsumerLogin(IConsumerLoginUseCase consumerLoginUseCase) : ControllerBase
{
    [HttpPost("consumer-login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> LoginAsync([FromBody] LoginDto data)
    {
        var response = await consumerLoginUseCase.LoginAsync(data);
        return Ok(response);
    }

}
