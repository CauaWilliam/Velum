using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Velum.Application.Interfaces.UseCases.Caregiver;
using Velum.Domain.Entities;
using Velum.Utils;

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
        var userId = User.GetUserId();
        
        var response = await _useCase.GetPatientsAsync(userId);
        return Ok(response);
    }
}
