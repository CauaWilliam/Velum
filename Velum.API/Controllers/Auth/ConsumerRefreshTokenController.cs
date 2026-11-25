using Microsoft.AspNetCore.Mvc;
using Velum.Application.Functions.Errors;
using Velum.Application.Interfaces.UseCases.Auth;
using Velum.Application.UseCase.Auth.Refresh;
using Velum.Application.UseCase.Auth.Refresh.dto;

namespace Velum.Controllers.Auth;

[Route("/api")]
[Tags("consumer-authentication")]
[ApiController]
public class ConsumerRefreshTokenController(IConsumerRefreshTokenUseCase consumerRefreshTokenUseCase ): ControllerBase
{
    [HttpPost("consumer-refresh-token")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RefreshTokenAsync([FromBody] RefreshTokenDto data)
    {
            var response = await consumerRefreshTokenUseCase.RefreshAsync(data);
            return Ok(response);
    }  
}