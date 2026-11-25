using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Velum.Application.Interfaces.UseCases.Commitment;
using Velum.Utils;

namespace Velum.Controllers.Commitment;

[Route("/api")]
[Tags("commitment")]
[ApiController]
public class GetCommitmentByPatientController(IGetCommitmentByPatientUseCase _useCase) : ControllerBase
{
    [Authorize]
    [HttpGet("get-commitment-by-patient/{patientId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCommitmentByPatient([FromRoute] Guid patientId)
    {
        var userId = User.GetUserId();
        
        var response = await _useCase.GetByPatientIdAsync(patientId, userId);
        return Ok(response);
    }
}