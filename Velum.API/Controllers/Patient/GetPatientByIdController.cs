using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Velum.Application.Interfaces.UseCases.Patient;
using Velum.Utils;

namespace Velum.Controllers.Patient;

[Route("/api")]
[Tags("Patient")]
[ApiController]
public class GetPatientByIdController(IGetPatientByIdUseCase _patientUseCase) : ControllerBase
{
    [HttpGet("get-patient-by-id/{id:guid}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> HandleAsync([FromRoute] Guid id)
    {
        var userId = User.GetUserId();
        
        var response = await _patientUseCase.GetByIdAsync(id, userId);
        return Ok(response);
    }
}
