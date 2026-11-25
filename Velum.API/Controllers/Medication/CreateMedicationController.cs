using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Velum.Application.Interfaces.UseCases.Medication;
using Velum.Application.UseCases.Medication.dto.Create;
using Velum.Utils;

namespace Velum.Controllers.Medication;

[Route("/api")]
[Tags("Medication")]
[ApiController]
public class CreateMedicationController(ICreateMedicationUseCase createMedicationUseCase) : ControllerBase
{
    [HttpPost("create-medication")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> HandleAsync([FromBody] CreateMedicationDto data)
    {
        var userId = User.GetUserId();
        
        var response = await createMedicationUseCase.HandleAsync(data, userId);
        return Created(string.Empty, response);
    }
}
