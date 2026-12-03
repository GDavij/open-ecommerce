using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Stock.API.Decorators.Authentication;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.DecrementStockUnits;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.ReleaseStockReservation;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.ReserveStockUnits;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.Stock.API.Controllers;

/// <summary>
/// Manages physical inventory stock counts, multi-item order reservations, and stock decrement commits.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[ApiController]
[Route("api/stock/v1/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IMessageBus _bus;

    public InventoryController(IMessageBus bus)
    {
        _bus = bus;
    }

    /// <summary>
    /// Reserves stock units for an active checkout order session.
    /// </summary>
    /// <param name="validator">Validator for reservation command.</param>
    /// <param name="command">Stock reservation payload including product ID, quantity, and reference order ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Stock successfully reserved.</response>
    /// <response code="400">Request validation failed or insufficient inventory available.</response>
    [HttpPost("Reservations")]
    [IsAuthenticated]
    public async Task<IActionResult> ReserveStock(
        [FromServices] AbstractValidator<ReserveStockUnitsCommand> validator,
        [FromBody] ReserveStockUnitsCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var response = await _bus.InvokeAsync<ReserveStockUnitsCommandResponse>(command, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Releases an existing stock reservation back to available inventory.
    /// </summary>
    /// <param name="validator">Validator for release command.</param>
    /// <param name="command">Reservation release payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Reservation successfully released.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost("Reservations/Release")]
    [IsAuthenticated]
    public async Task<IActionResult> ReleaseReservation(
        [FromServices] AbstractValidator<ReleaseStockReservationCommand> validator,
        [FromBody] ReleaseStockReservationCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var response = await _bus.InvokeAsync<ReleaseStockReservationCommandResponse>(command, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Decrements inventory units permanently following order fulfillment or physical dispatch.
    /// </summary>
    /// <param name="validator">Validator for decrement command.</param>
    /// <param name="command">Stock decrement payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Inventory successfully decremented.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost("Decrement")]
    [IsAuthenticated]
    public async Task<IActionResult> DecrementStock(
        [FromServices] AbstractValidator<DecrementStockUnitsCommand> validator,
        [FromBody] DecrementStockUnitsCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var response = await _bus.InvokeAsync<DecrementStockUnitsCommandResponse>(command, cancellationToken);
        return Ok(response);
    }
}
