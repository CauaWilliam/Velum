using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Velum.Application.Interfaces.UseCases.Patient;
using Velum.Domain.Entities;
using Velum.Utils;

namespace Velum.Controllers.Patient;

[Route("/api")]
[Tags("Patient")]
[ApiController]
public class DeletePatientController(IDeletePatientUseCase _useCase) : ControllerBase
{
    [HttpDelete("delete-patient/{id:guid}")]
    [Authorize(Roles = nameof(Role.Consumer))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> HandleAsync([FromRoute] Guid id)
    {
        var userId = User.GetUserId();

        await _useCase.HandleAsync(id, userId);
        return NoContent();
    }
}
