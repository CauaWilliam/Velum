using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Velum.Application.Interfaces.UseCases.Users;
using Velum.Application.UseCase.Caregiver.dto.Create;
using Velum.Domain.Entities;
using Velum.Utils;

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
        var userId = User.GetUserId();
        
        string role = Role.Caregiver.ToString();
        var response = await _createCaregiverUseCase.HandleAsync(data, role, userId);
        return Ok(response);
    }
}

