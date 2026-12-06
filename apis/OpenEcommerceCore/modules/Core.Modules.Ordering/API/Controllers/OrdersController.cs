using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Ordering.Domain.Contracts.Http.Commands.OrderOperations;
using Core.Modules.Ordering.Domain.Contracts.Http.Models;
using Core.Modules.Shared.Domain.Constants;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.Ordering.API.Controllers;

/// <summary>
/// Orchestrates customer order checkout, multi-item inventory reservations, order queries, and cancellations.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[Authorize(Policy = AuthPolicies.OrderingCheckout)]
[ApiController]
[Route("api/ordering/v1/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IMessageBus _bus;

    public OrdersController(IMessageBus bus)
    {
        _bus = bus;
    }

    /// <summary>
    /// Executes the checkout saga: verifies stock, reserves inventory, clears cart, and creates the order.
    /// </summary>
    /// <param name="validator">Validator for checkout parameters.</param>
    /// <param name="handler">Checkout command handler.</param>
    /// <param name="command">Checkout payload containing customer ID, delivery address ID, and payment method.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Order successfully placed.</response>
    /// <response code="400">Checkout failed or insufficient stock available.</response>
    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(
        [FromServices] AbstractValidator<CheckoutOrderCommand> validator,
        [FromServices] ICheckoutOrderCommandHandler handler,
        [FromBody] CheckoutOrderCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var response = await handler.Handle(command, cancellationToken);
        if (!response.Success)
        {
            return BadRequest(response);
        }

        return Ok(response);
    }

    /// <summary>
    /// Lists historical customer orders, optionally filtered by customer ID. When customerId is omitted, returns all enterprise orders.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="handler">Query handler for retrieving orders.</param>
    /// <param name="customerId">Optional unique identifier of the customer.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">List of orders.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet]
    public async Task<IActionResult> GetCustomerOrders(
        [FromServices] AbstractValidator<GetCustomerOrdersQuery> validator,
        [FromServices] IGetCustomerOrdersQueryHandler handler,
        [FromQuery] Guid? customerId,
        CancellationToken cancellationToken)
    {
        var query = new GetCustomerOrdersQuery { CustomerId = customerId };
        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var orders = await handler.Handle(query, cancellationToken);
        return Ok(orders);
    }

    /// <summary>
    /// Retrieves a specific order by its unique identifier.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="handler">Query handler for retrieving the order.</param>
    /// <param name="id">The order unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Order details returned.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrderById(
        [FromServices] AbstractValidator<GetOrderByIdQuery> validator,
        [FromServices] IGetOrderByIdQueryHandler handler,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var query = new GetOrderByIdQuery { OrderId = id };
        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var order = await handler.Handle(query, cancellationToken);
        return Ok(order);
    }

    /// <summary>
    /// Cancels an existing order and releases reserved stock back to available inventory.
    /// </summary>
    /// <param name="validator">Validator for command payload.</param>
    /// <param name="handler">Command handler for order cancellation.</param>
    /// <param name="id">The order unique identifier.</param>
    /// <param name="command">Cancellation details including optional reason.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Order cancelled successfully.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> CancelOrder(
        [FromServices] AbstractValidator<CancelOrderCommand> validator,
        [FromServices] ICancelOrderCommandHandler handler,
        [FromRoute] Guid id,
        [FromBody] CancelOrderCommand command,
        CancellationToken cancellationToken)
    {
        if (command.OrderId != id && command.OrderId == Guid.Empty)
        {
            command = command with { OrderId = id };
        }

        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var order = await handler.Handle(command, cancellationToken);
        return Ok(order);
    }
}
