using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Velum.Application.Interfaces.UseCases.Medication;

namespace Velum.Controllers.Medication;

[Route("/api")]
[Tags("Medication")]
[ApiController]
public class GetMedicationByIdController(IGetMedicationByIdUseCase _useCase) : ControllerBase
{
    [HttpGet("get-medication-by-id/{id:guid}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> HandleAsync([FromRoute] Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userId, out var userGuid))
        {
            throw new InvalidOperationException("O ID do usuário é inválido.");
        }

        var response = await _useCase.GetByIdAsync(id, userGuid);
        return Ok(response);
    }
}
