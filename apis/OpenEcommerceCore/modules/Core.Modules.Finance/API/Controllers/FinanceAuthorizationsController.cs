using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Finance.Domain.Contracts.Http;
using Core.Modules.Finance.Domain.Contracts.Http.Models;
using Core.Modules.Shared.Domain.Constants;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.Finance.API.Controllers;

/// <summary>
/// Manages financial procurement approvals and budget clearance for supplier restock orders.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[Authorize(Policy = AuthPolicies.FinanceAuthorize)]
[ApiController]
[Route("api/finance/v1/[controller]")]
public class FinanceAuthorizationsController : ControllerBase
{
    private readonly IMessageBus _bus;

    public FinanceAuthorizationsController(IMessageBus bus)
    {
        _bus = bus;
    }

    /// <summary>
    /// Approves a pending restock purchase order and commits financial budget authorization.
    /// </summary>
    /// <param name="validator">Validator for approval parameters.</param>
    /// <param name="restockOrderId">The unique identifier of the restock order.</param>
    /// <param name="command">Approval command containing authorizer ID and optional notes.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Restock order approved and financial clearance granted.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost("{restockOrderId}/approve")]
    public async Task<IActionResult> ApproveRestockOrder(
        [FromServices] AbstractValidator<ApproveRestockOrderCommand> validator,
        [FromRoute] Guid restockOrderId,
        [FromBody] ApproveRestockOrderCommand command,
        CancellationToken cancellationToken)
    {
        if (command.RestockOrderId != restockOrderId && command.RestockOrderId == Guid.Empty)
        {
            command = command with { RestockOrderId = restockOrderId };
        }

        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var result = await _bus.InvokeAsync<PurchaseAuthorizationResponse>(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Denies a pending restock purchase order and releases reserved budget allocations.
    /// </summary>
    /// <param name="validator">Validator for denial parameters.</param>
    /// <param name="restockOrderId">The unique identifier of the restock order.</param>
    /// <param name="command">Denial command containing authorizer ID and justification reason.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Restock order denied.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost("{restockOrderId}/deny")]
    public async Task<IActionResult> DenyRestockOrder(
        [FromServices] AbstractValidator<DenyRestockOrderCommand> validator,
        [FromRoute] Guid restockOrderId,
        [FromBody] DenyRestockOrderCommand command,
        CancellationToken cancellationToken)
    {
        if (command.RestockOrderId != restockOrderId && command.RestockOrderId == Guid.Empty)
        {
            command = command with { RestockOrderId = restockOrderId };
        }

        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var result = await _bus.InvokeAsync<PurchaseAuthorizationResponse>(command, cancellationToken);
        return Ok(result);
    }
}
