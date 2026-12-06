using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading;
using Core.Modules.Shipping.Infrastructure.Persistence;
using Core.Modules.Shipping.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shipping.Domain.Contracts.Http.Commands;
using Core.Modules.Shipping.Domain.Contracts.Http.Models;
using Core.Modules.Shipping.Domain.Contracts.Http.Queries;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.Shipping.API.Controllers;

/// <summary>
/// Manages courier delivery manifests (romaneios de carga), multi-stop route sequencing, and batch dispatching.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[Authorize(Policy = AuthPolicies.ShippingManage)]
[ApiController]
[Route("api/shipping/v1/[controller]")]
public class ManifestsController : ControllerBase
{
    private readonly IMessageBus _bus;

    public ManifestsController(IMessageBus bus)
    {
        _bus = bus;
    }

    /// <summary>
    /// Creates a new delivery manifest grouping multiple parcels for a courier delivery run.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateManifest(
        [FromServices] IValidator<CreateDeliveryManifestCommand> validator,
        [FromBody] CreateDeliveryManifestCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        try
        {
            var result = await _bus.InvokeAsync<DeliveryManifestResponse>(command, cancellationToken);
            return Created($"/api/shipping/v1/Manifests/{result.Id}", result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Dispatches a delivery manifest, transitioning all contained shipments to out-for-delivery.
    /// </summary>
    [HttpPost("{id:guid}/dispatch")]
    public async Task<IActionResult> DispatchManifest(
        [FromServices] IValidator<DispatchDeliveryManifestCommand> validator,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var command = new DispatchDeliveryManifestCommand { ManifestId = id };
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        try
        {
            var result = await _bus.InvokeAsync<DeliveryManifestResponse>(command, cancellationToken);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Marks a specific delivery stop inside the manifest as completed.
    /// </summary>
    [HttpPost("{id:guid}/stops/{shipmentId:guid}/complete")]
    public async Task<IActionResult> CompleteManifestStop(
        [FromServices] IValidator<CompleteManifestStopCommand> validator,
        [FromRoute] Guid id,
        [FromRoute] Guid shipmentId,
        CancellationToken cancellationToken)
    {
        if (ShippingProfileAccess.IsDriver(User))
        {
            var courier = ShippingProfileAccess.CourierId(User);
            var context = HttpContext.RequestServices.GetRequiredService<IShippingContext>();
            if (courier is null || !await context.DeliveryManifests.AnyAsync(m => m.Id == id && m.CourierId == courier, cancellationToken)
                || !await context.DeliveryManifestStops.AnyAsync(s => s.ManifestId == id && s.ShipmentId == shipmentId, cancellationToken)
                || !await context.Shipments.AnyAsync(s => s.Id == shipmentId && s.CourierId == courier, cancellationToken)) return NotFound();
            if (!await context.Shipments.AnyAsync(s => s.Id == shipmentId && s.Status == ShipmentStatus.Delivered, cancellationToken))
                return BadRequest(new { message = "Recipient verification must complete before the manifest stop." });
        }
        var command = new CompleteManifestStopCommand { ManifestId = id, ShipmentId = shipmentId };
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        try
        {
            var result = await _bus.InvokeAsync<DeliveryManifestResponse>(command, cancellationToken);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Lists all delivery manifests, with optional filters for courier or status.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetManifests(
        [FromQuery] Guid? courierId,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        if (ShippingProfileAccess.IsDriver(User))
        {
            courierId = ShippingProfileAccess.CourierId(User);
            if (courierId is null) return Ok(Array.Empty<DeliveryManifestResponse>());
        }
        var result = await _bus.InvokeAsync<IReadOnlyList<DeliveryManifestResponse>>(
            new GetDeliveryManifestsQuery(courierId, status), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Retrieves full details, stops, and status of a delivery manifest.
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetManifestById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _bus.InvokeAsync<DeliveryManifestResponse?>(new GetDeliveryManifestByIdQuery(id), cancellationToken);
        if (ShippingProfileAccess.IsDriver(User) && (ShippingProfileAccess.CourierId(User) is not Guid courier || result?.CourierId != courier)) return NotFound();
        if (result is null)
            return NotFound(new { message = $"Delivery manifest {id} was not found." });

        return Ok(result);
    }
}
