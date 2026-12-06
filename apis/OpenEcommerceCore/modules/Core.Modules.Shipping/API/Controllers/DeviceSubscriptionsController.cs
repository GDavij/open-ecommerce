using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shipping.Domain.Contracts.Http.Commands;
using Core.Modules.Shipping.Infrastructure.Push;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Wolverine;

namespace Core.Modules.Shipping.API.Controllers;

/// <summary>
/// Stores browser push subscriptions for a shipment and exposes the VAPID public key.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[Authorize(Policy = AuthPolicies.ShippingDeliver)]
[ApiController]
[Route("api/shipping/v1/device-subscriptions")]
public class DeviceSubscriptionsController : ControllerBase
{
    private readonly IMessageBus _bus;

    public DeviceSubscriptionsController(IMessageBus bus)
    {
        _bus = bus;
    }

    /// <summary>
    /// Returns the configured VAPID public key used to create a browser push subscription.
    /// </summary>
    /// <response code="200">Public key is configured.</response>
    /// <response code="204">Public key is not configured.</response>
    [HttpGet("vapid-public-key")]
    public IActionResult GetVapidPublicKey([FromServices] IConfiguration configuration)
    {
        var publicKey = configuration["OpenEcommerce:WebPush:PublicKey"];
        if (string.IsNullOrWhiteSpace(publicKey))
            publicKey = VapidKeySource.DevelopmentPair()?.Public;
        if (string.IsNullOrWhiteSpace(publicKey))
            return NoContent();

        return Ok(new VapidPublicKeyResponse { PublicKey = publicKey });
    }

    /// <summary>
    /// Persists a Web Push subscription for status changes of one shipment.
    /// </summary>
    /// <param name="validator">Validator for the subscription command.</param>
    /// <param name="command">Endpoint, p256dh, auth, and tracking number.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="201">Subscription stored.</response>
    /// <response code="400">Request validation failed.</response>
    /// <response code="404">Tracking number was not found.</response>
    [HttpPost]
    public async Task<IActionResult> Register(
        [FromServices] IValidator<RegisterDeviceSubscriptionCommand> validator,
        [FromBody] RegisterDeviceSubscriptionCommand command,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(validation.Errors);

        var result = await _bus.InvokeAsync<DeviceSubscriptionResponse?>(command, cancellationToken);
        if (result is null)
            return NotFound();

        return Created($"/api/shipping/v1/device-subscriptions/{result.Id}", result);
    }
}
