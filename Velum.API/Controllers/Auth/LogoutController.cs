using Microsoft.AspNetCore.Mvc;
using Velum.Application.Interfaces.UseCases.Auth;
using Velum.Application.UseCases.Auth.Logout.dto;

namespace Velum.Controllers.Auth;

[Route("/api")]
[Tags("Authentication")]
[ApiController]
public class LogoutController(ILogoutUseCase logoutUseCase) : ControllerBase
{
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> LogoutAsync([FromBody] LogoutDto data)
    {
        await logoutUseCase.HandleAsync(data);
        return Ok(new { message = "Logout realizado com sucesso." });
    }
}
