using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Velum.Application.Interfaces.UseCases.Auth;
using Velum.Application.UseCase.Auth.Login.dto;

namespace Velum.Controllers.Auth;

[Route("/api")]
[Tags("caregiver-authentication")]
[ApiController]
public class CaregiverLogin(ICaregiverLoginUseCase _caregiverLoginUseCase) : ControllerBase
{
    [HttpPost("caregiver-login")]
    [EnableRateLimiting("fixed")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> LoginAsync([FromBody] LoginDto data)
    {
        var response = await _caregiverLoginUseCase.LoginAsync(data);
        return Ok(response);
    }
}