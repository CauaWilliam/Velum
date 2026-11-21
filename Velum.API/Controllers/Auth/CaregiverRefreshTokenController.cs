using Microsoft.AspNetCore.Mvc;
using Velum.Application.Interfaces.UseCases.Auth;
using Velum.Application.UseCase.Auth.Refresh.dto;

namespace Velum.Controllers.Auth;

[Route("/api")]
[Tags("caregiver-authentication")]
[ApiController]
public class CaregiverRefreshTokenController(ICaregiverRefreshTokenUseCase _caregiverRefreshTokenUseCase ): ControllerBase
{
    [HttpPost("caregiver-refresh-token")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RefreshAsync([FromBody] RefreshTokenDto data)
    {
        var response = await _caregiverRefreshTokenUseCase.RefreshAsync(data);
        return Ok(response);
    }
}