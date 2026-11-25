using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Velum.Application.Interfaces.UseCases.Medication;
using Velum.Utils;

namespace Velum.Controllers.Medication;

[Route("/api")]
[Tags("Medication")]
[ApiController]
public class GetMedicationsByPatientController(IGetMedicationsByPatientUseCase _useCase) : ControllerBase
{
    [HttpGet("get-medications-by-patient/{patientId:guid}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> HandleAsync([FromRoute] Guid patientId)
    {
        var userId = User.GetUserId();

        var response = await _useCase.GetByPatientIdAsync(patientId, userId);
        return Ok(response);
    }
}
