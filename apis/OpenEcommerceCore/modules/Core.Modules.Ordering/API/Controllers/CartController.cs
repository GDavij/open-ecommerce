using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Ordering.Domain.Contracts.Http.Commands.AddCartItem;
using Core.Modules.Ordering.Domain.Contracts.Http.Commands.CartOperations;
using Core.Modules.Ordering.Domain.Contracts.Http.Models;
using Core.Modules.Shared.Domain.Constants;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.Modules.Ordering.API.Controllers;

/// <summary>
/// Manages customer shopping cart sessions, item additions, quantity adjustments, and basket clearing.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[Authorize(Policy = AuthPolicies.OrderingCheckout)]
[ApiController]
[Route("api/ordering/v1/[controller]")]
public class CartController : ControllerBase
{

    /// <summary>
    /// Retrieves the current active shopping cart for a customer.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="handler">Query handler.</param>
    /// <param name="customerId">The unique identifier of the customer.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">The current shopping cart state.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet]
    public async Task<IActionResult> GetCart(
        [FromServices] AbstractValidator<GetCustomerCartQuery> validator,
        [FromServices] IGetCustomerCartQueryHandler handler,
        [FromQuery] Guid customerId,
        CancellationToken cancellationToken)
    {
        var query = new GetCustomerCartQuery { CustomerId = customerId };
        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var cart = await handler.Handle(query, cancellationToken);
        return Ok(cart);
    }

    /// <summary>
    /// Adds a product item and desired quantity to the customer's cart.
    /// </summary>
    /// <param name="validator">Validator for command payload.</param>
    /// <param name="handler">Command handler.</param>
    /// <param name="command">Cart item addition details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Updated shopping cart state.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost("items")]
    public async Task<IActionResult> AddItem(
        [FromServices] AbstractValidator<AddCartItemCommand> validator,
        [FromServices] IAddCartItemCommandHandler handler,
        [FromBody] AddCartItemCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var cart = await handler.Handle(command, cancellationToken);
        return Ok(cart);
    }

    /// <summary>
    /// Updates the quantity of a specific product already present in the shopping cart.
    /// </summary>
    /// <param name="validator">Validator for command payload.</param>
    /// <param name="handler">Command handler.</param>
    /// <param name="productId">The product unique identifier.</param>
    /// <param name="command">Updated quantity command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Updated shopping cart state.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPut("items/{productId}")]
    public async Task<IActionResult> UpdateItemQuantity(
        [FromServices] AbstractValidator<UpdateCartItemQuantityCommand> validator,
        [FromServices] IUpdateCartItemQuantityCommandHandler handler,
        [FromRoute] Guid productId,
        [FromBody] UpdateCartItemQuantityCommand command,
        CancellationToken cancellationToken)
    {
        if (command.ProductId != productId && command.ProductId == Guid.Empty)
        {
            command = command with { ProductId = productId };
        }

        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var cart = await handler.Handle(command, cancellationToken);
        return Ok(cart);
    }

    /// <summary>
    /// Removes a product item from the customer's shopping cart.
    /// </summary>
    /// <param name="validator">Validator for command parameters.</param>
    /// <param name="handler">Command handler.</param>
    /// <param name="productId">The product unique identifier to remove.</param>
    /// <param name="customerId">The customer unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Updated shopping cart state.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpDelete("items/{productId}")]
    public async Task<IActionResult> RemoveItem(
        [FromServices] AbstractValidator<RemoveFromCartCommand> validator,
        [FromServices] IRemoveFromCartCommandHandler handler,
        [FromRoute] Guid productId,
        [FromQuery] Guid customerId,
        CancellationToken cancellationToken)
    {
        var command = new RemoveFromCartCommand { CustomerId = customerId, ProductId = productId };
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var cart = await handler.Handle(command, cancellationToken);
        return Ok(cart);
    }

    /// <summary>
    /// Clears all items from the customer's shopping cart.
    /// </summary>
    /// <param name="validator">Validator for command parameters.</param>
    /// <param name="handler">Command handler.</param>
    /// <param name="customerId">The customer unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Empty shopping cart state.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpDelete]
    public async Task<IActionResult> ClearCart(
        [FromServices] AbstractValidator<ClearCartCommand> validator,
        [FromServices] IClearCartCommandHandler handler,
        [FromQuery] Guid customerId,
        CancellationToken cancellationToken)
    {
        var command = new ClearCartCommand { CustomerId = customerId };
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var cart = await handler.Handle(command, cancellationToken);
        return Ok(cart);
    }
}
