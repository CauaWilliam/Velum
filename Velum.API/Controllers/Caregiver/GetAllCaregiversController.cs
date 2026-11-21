using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Velum.Application.Interfaces.UseCases.Users;
using Velum.Domain.Entities;

namespace Velum.Controllers.Caregiver;

[Route("/api")]
[Tags("caregiver")]
public class GetAllCaregiversController(IGetAllCaregiverUseCase _caregiverUseCase) : ControllerBase
{
    [HttpGet("get-all-caregivers")]
    [Authorize(Roles = nameof(Role.Consumer))]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAllCaregivers(int pageNumber, int pageSize)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userId, out var userGuid))
        {
            throw new InvalidOperationException("O ID do usuário é inválido.");
        }
        
        var response = await _caregiverUseCase.GetAllAsync(userGuid, pageNumber, pageSize);
        return Ok(response);
    }
}