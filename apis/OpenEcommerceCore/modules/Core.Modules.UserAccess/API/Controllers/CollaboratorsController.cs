using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shared.Domain.ResultObjects;
using Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Collaborators.CreateCollaboratorSession;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.UserAccess.API.Controllers;

/// <summary>
/// Authenticates staff collaborators, validates credentials, and issues JWT security tokens.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[ApiController]
[Route("api/user-access/v1/[controller]")]
public class CollaboratorsController : ControllerBase
{
    private readonly IMessageBus _bus;

    public CollaboratorsController(IMessageBus bus)
    {
        _bus = bus;
    }

    /// <summary>
    /// Authenticates a staff collaborator via email and password, issuing a signed JWT Bearer session token.
    /// </summary>
    /// <param name="validator">Validator for credentials command.</param>
    /// <param name="command">Collaborator login credentials payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Session successfully created and JWT token issued.</response>
    /// <response code="400">Request validation failed or invalid login credentials.</response>
    [HttpPost("Session")]
    public async Task<IActionResult> CreateCollaboratorSession([FromServices] AbstractValidator<CreateCollaboratorSessionCommand> validator, [FromBody] CreateCollaboratorSessionCommand command, CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var result = await _bus.InvokeAsync<ValidationResult<CreateCollaboratorSessionResponse>>(command, cancellationToken);
        return StatusCode((int)result.Code, result);
    }
}
