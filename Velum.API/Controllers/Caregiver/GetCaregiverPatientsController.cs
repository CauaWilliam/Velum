using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Velum.Application.Interfaces.UseCases.Caregiver;
using Velum.Domain.Entities;

namespace Velum.Controllers.Caregiver;

[Route("/api")]
[Tags("caregiver")]
[ApiController]
public class GetCaregiverPatientsController(IGetCaregiverPatientsUseCase _useCase) : ControllerBase
{
    [HttpGet("get-caregiver-patients")]
    [Authorize(Roles = nameof(Role.Caregiver))]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> HandleAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userId, out var userGuid))
        {
            throw new InvalidOperationException("O ID do usuário é inválido.");
        }

        var response = await _useCase.GetPatientsAsync(userGuid);
        return Ok(response);
    }
}
