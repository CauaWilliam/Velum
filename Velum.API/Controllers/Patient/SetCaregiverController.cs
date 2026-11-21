using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Velum.Application.Interfaces.UseCases.Patient;
using Velum.Application.UseCases.Patient;
using Velum.Application.UseCases.Patient.dto.SetCaregiver;
using Velum.Domain.Entities;

namespace Velum.Controllers.Patient;

[Route("/api")]
[Tags("Patient")]
[ApiController]
public class SetCaregiverController(ISetCaregiverUseCase _useCase) : ControllerBase
{
    [HttpPost("set-caregiver")]
    [Authorize(Roles = nameof(Role.Consumer))]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> HandleAsync(SetCaregiverDto data)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userId, out var userGuid))
        {
            throw new InvalidOperationException("O ID do usuário é inválido.");
        }
        
        var response = await _useCase.HandleAsync(data, userGuid);
        return Ok(response);
    }
}