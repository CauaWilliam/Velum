using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Velum.Application.Interfaces.UseCases.Patient;
using Velum.Domain.Entities;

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
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userId, out var userGuid))
        {
            throw new InvalidOperationException("O ID do usuário é inválido.");
        }
        
        var response = await _patientUseCase.GetAllAsync(userGuid, pageNumber, pageSize);
        return Ok(response);
    }
}