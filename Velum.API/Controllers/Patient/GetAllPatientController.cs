using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Velum.Application.Interfaces.UseCases.Patient;
using Velum.Domain.Entities;
using Velum.Utils;

namespace Velum.Controllers.Patient;

[Route("/api")]
[Tags("Patient")]
public class GetAllPatientController(IGetAllPatientUseCase _patientUseCase) : ControllerBase
{
    [HttpGet("get-all-patients")]
    [Authorize(Roles = nameof(Role.Consumer))]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAllPatients(int pageNumber, int pageSize)
    {
        var userId = User.GetUserId();
        
        var response = await _patientUseCase.GetAllAsync(userId, pageNumber, pageSize);
        return Ok(response);
    }
}