using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shared.Domain.ResultObjects;
using Core.Modules.UserAccess.API.Decorators.Authentication;
using Core.Modules.UserAccess.Domain.Contracts.Http.Queries.Auth.GetPermissions;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.UserAccess.API.Controllers;

/// <summary>
/// Handles user authorization permissions discovery, role evaluations, and claims verification.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[ApiController]
[Route("api/user-access/v1/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMessageBus _bus;

    public AuthController(IMessageBus bus)
    {
        _bus = bus;
    }

    /// <summary>
    /// Discovers and returns all granular permission strings granted to the currently authenticated identity.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">List of granted permission identifiers.</response>
    /// <response code="401">Caller is unauthenticated.</response>
    [IsAllowed]
    [HttpGet("permissions")]
    public async Task<IActionResult> GetPermissions(CancellationToken cancellationToken)
    {
        var permissions = await _bus.InvokeAsync<EvaluationResult<IEnumerable<string>>>(new GetPermissionsQuery(), cancellationToken);
        return Ok(permissions);
    }
}
