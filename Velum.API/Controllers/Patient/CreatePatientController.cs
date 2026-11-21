using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Velum.Application.Interfaces.UseCases.Patient;
using Velum.Application.UseCase.Patient.Create.dto;
using Velum.Domain.Entities;

namespace Velum.Controllers.Patient;
[Route("/api")]
[Tags("Patient")]
[ApiController]
public class CreatePatientController(ICreatePatientUseCase createPatientUseCase): ControllerBase
{
    [HttpPost("create-patient")]
    [Authorize(Roles = nameof(Role.Consumer))]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> HandleAsync([FromBody] CreatePatientDto data)
    {
        var getUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var userId = Guid.Parse(getUserId);

        var response = await createPatientUseCase.HandleAsync(data, userId);
        return Ok(response);
    }
}