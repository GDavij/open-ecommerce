using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shared.Domain.DataStructures;
using Core.Modules.Stock.API.Decorators.Authentication;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.RestockOrders;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.RestockOrders;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.Stock.API.Controllers;

/// <summary>
/// Manages supplier procurement restock orders, line items, supplier demand messaging, and warehouse intake.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[ApiController]
[Route("api/stock/v1/[controller]")]
public class RestockOrdersController : ControllerBase
{
    private readonly IMessageBus _bus;

    public RestockOrdersController(IMessageBus bus)
    {
        _bus = bus;
    }

    /// <summary>
    /// Creates a new procurement restock order for a supplier with itemized quantities and estimated pricing.
    /// </summary>
    /// <param name="validator">Validator for command payload.</param>
    /// <param name="command">Restock order creation payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="201">Restock order created successfully.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost]
    [IsAuthenticated]
    public async Task<IActionResult> CreateRestockOrder(
        [FromServices] AbstractValidator<CreateRestockOrderCommand> validator,
        [FromBody] CreateRestockOrderCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var response = await _bus.InvokeAsync<CreateRestockOrderCommandResponse>(command, cancellationToken);
        return Created($"/api/stock/v1/RestockOrders/{response.Id}", response);
    }

    /// <summary>
    /// Searches procurement restock orders filtered by supplier, status, or date with pagination.
    /// </summary>
    /// <param name="validator">Validator for search query parameters.</param>
    /// <param name="query">Search filter and pagination options.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Paginated list of restock order summaries.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet]
    [IsAuthenticated]
    public async Task<IActionResult> SearchRestockOrders(
        [FromServices] AbstractValidator<SearchRestockOrdersQuery> validator,
        [FromQuery] SearchRestockOrdersQuery query,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var result = await _bus.InvokeAsync<PaginatedList<RestockOrderSummaryResponse>>(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves full details, line items, and audit messages for a restock order.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="id">The restock order unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Restock order details returned.</response>
    /// <response code="404">Restock order not found.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet("{id}")]
    [IsAuthenticated]
    public async Task<IActionResult> GetRestockOrder(
        [FromServices] AbstractValidator<GetRestockOrderQuery> validator,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var query = new GetRestockOrderQuery(id);
        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var result = await _bus.InvokeAsync<RestockOrderDetailsResponse?>(query, cancellationToken);
        if (result is null)
            return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// Cancels a pending restock order.
    /// </summary>
    /// <param name="validator">Validator for command parameters.</param>
    /// <param name="id">The restock order unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Restock order cancelled successfully.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpDelete("{id}")]
    [IsAuthenticated]
    public async Task<IActionResult> CancelRestockOrder(
        [FromServices] AbstractValidator<CancelRestockOrderCommand> validator,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var command = new CancelRestockOrderCommand(id);
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var response = await _bus.InvokeAsync<CancelRestockOrderCommandResponse>(command, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Dispatches a demand notification or inquiry message associated with a restock order.
    /// </summary>
    /// <param name="validator">Validator for command payload.</param>
    /// <param name="id">The restock order unique identifier.</param>
    /// <param name="body">Message content, sender collaborator, and sector.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Demand message recorded and dispatched.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost("{id}/demand-message")]
    [IsAuthenticated]
    public async Task<IActionResult> SendDemandMessage(
        [FromServices] AbstractValidator<SendDemandMessageCommand> validator,
        [FromRoute] Guid id,
        [FromBody] SendDemandMessageBody body,
        CancellationToken cancellationToken)
    {
        var command = new SendDemandMessageCommand(id, body.SenderCollaboratorId, body.SenderSector, body.Content);
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var response = await _bus.InvokeAsync<SendDemandMessageCommandResponse>(command, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Confirms physical delivery receipt of restock shipment and updates inventory quantities.
    /// </summary>
    /// <param name="validator">Validator for command parameters.</param>
    /// <param name="id">The restock order unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Shipment receipt confirmed and stock incremented.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost("{id}/receive")]
    [IsAuthenticated]
    public async Task<IActionResult> ReceiveRestockShipment(
        [FromServices] AbstractValidator<ReceiveRestockShipmentCommand> validator,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var command = new ReceiveRestockShipmentCommand(id);
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var response = await _bus.InvokeAsync<ReceiveRestockShipmentCommandResponse>(command, cancellationToken);
        return Ok(response);
    }
}

/// <summary>
/// Request payload for sending demand messages on restock orders.
/// </summary>
public record SendDemandMessageBody(Guid SenderCollaboratorId, string SenderSector, string Content);
