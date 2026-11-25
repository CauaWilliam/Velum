using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Velum.Application.Interfaces.UseCases.Commitment;
using Velum.Application.UseCases.Commitment.dto.Create;
using Velum.Utils;

namespace Velum.Controllers.Commitment;

[Route("/api")]
[Tags("commitment")]
[ApiController]
public class CreateCommitmentController(ICreateCommitmentUseCase createCommitmentUseCase) : ControllerBase
{
    [HttpPost("create-commitment")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> HandleAsync([FromBody] CreateCommitmentDto data)
    {
        var userId = User.GetUserId();
        
        var response = await createCommitmentUseCase.HandleAsync(data, userId);
        return Created(string.Empty, response);
    }
}
