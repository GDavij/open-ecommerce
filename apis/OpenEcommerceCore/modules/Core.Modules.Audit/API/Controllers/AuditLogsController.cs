using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Audit.Domain.Contracts.Http.Queries.AuditLogs;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shared.Domain.DataStructures;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.Modules.Audit.API.Controllers;

/// <summary>
/// Exposes compliance query access to the immutable security and domain audit log ledger.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[Authorize(Policy = AuthPolicies.AuditRead)]
[ApiController]
[Route("api/audit/v1/[controller]")]
public class AuditLogsController : ControllerBase
{
    private readonly ISearchAuditLogsQueryHandler _handler;

    public AuditLogsController(ISearchAuditLogsQueryHandler handler)
    {
        _handler = handler;
    }

    /// <summary>
    /// Searches immutable audit log entries filtered by module, action, actor, or date range.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="query">Audit log search criteria and pagination options.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Paginated list of immutable audit log entries.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet]
    public async Task<IActionResult> SearchAuditLogs(
        [FromServices] AbstractValidator<SearchAuditLogsQuery> validator,
        [FromQuery] SearchAuditLogsQuery query,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var result = await _handler.Handle(query, cancellationToken);
        return Ok(result);
    }
}
