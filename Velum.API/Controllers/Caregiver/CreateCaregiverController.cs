using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Velum.Application.Interfaces.UseCases.Users;
using Velum.Application.UseCase.Caregiver.dto.Create;
using Velum.Domain.Entities;

namespace Velum.Controllers.Caregiver;

[ApiController]
[Route("/api")]
[Tags("caregiver")]
public class CreateCaregiverController(ICreateCaregiverUseCase _createCaregiverUseCase) : ControllerBase
{
    [Authorize(Roles = nameof(Role.Consumer))]
    [HttpPost("create-caregiver")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateUserAsync([FromBody] CreateCaregiverDto data)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userId, out var userGuid))
        {
            throw new InvalidOperationException("O ID do usuário é inválido.");
        }
        
        
        string role = Role.Caregiver.ToString();
        var response = await _createCaregiverUseCase.HandleAsync(data, role, userGuid);
        return Ok(response);
    }
}

