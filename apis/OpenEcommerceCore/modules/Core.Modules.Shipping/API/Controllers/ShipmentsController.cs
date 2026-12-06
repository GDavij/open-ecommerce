using System;
using System.Text.Json;
using System.Linq;
using Core.Modules.Shipping.Infrastructure.Persistence;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shipping.Domain.Contracts.Http.Commands;
using Core.Modules.Shipping.Domain.Contracts.Http.Models;
using Core.Modules.Shipping.Domain.Contracts.Http.Queries;
using Core.Modules.Shipping.Domain.Contracts.Services;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.Shipping.API.Controllers;

/// <summary>
/// Manages last-mile delivery shipments, parcel dispatch, courier GPS waypoints, and real-time package tracking.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[Authorize(Policy = AuthPolicies.ShippingManage)]
[ApiController]
[Route("api/shipping/v1/[controller]")]
public class ShipmentsController : ControllerBase
{
    private readonly IMessageBus _bus;
    private readonly IShippingContext _context;

    public ShipmentsController(IMessageBus bus, IShippingContext context)
    {
        _bus = bus;
        _context = context;
    }

    /// <summary>
    /// Lists all shipments with optional status and search filters.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ListShipments(
        [FromQuery] string? status,
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var result = await _bus.InvokeAsync<IReadOnlyList<ShipmentResponse>>(
            new ListShipmentsQuery(status, search),
            cancellationToken);
        if (ShippingProfileAccess.IsDriver(User))
            return Ok(result.Where(s => ShippingProfileAccess.CourierId(User) is Guid courier && s.CourierId == courier)
                .Select(s => s with { DeliveryVerificationCode = string.Empty }).ToArray());
        return Ok(result);
    }

    /// <summary>
    /// Dispatches an order shipment, generates a unique tracking number, and assigns courier details.
    /// </summary>
    /// <param name="validator">Validator for dispatch command.</param>
    /// <param name="command">Dispatch parameters including order ID, carrier, and delivery address.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="201">Shipment created and dispatched successfully.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost]
    public async Task<IActionResult> DispatchShipment(
        [FromServices] IValidator<DispatchShipmentCommand> validator,
        [FromBody] DispatchShipmentCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var result = await _bus.InvokeAsync<ShipmentResponse>(command, cancellationToken);
        return Created($"/api/shipping/v1/Shipments/{result.TrackingNumber}", result);
    }

    /// <summary>
    /// Ingests live GPS telemetry coordinates from a courier device and broadcasts updates via SignalR.
    /// </summary>
    /// <param name="validator">Validator for waypoint command.</param>
    /// <param name="id">The shipment unique identifier.</param>
    /// <param name="command">GPS coordinate payload with latitude, longitude, speed, and heading.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Waypoint recorded and broadcasted.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost("{id}/waypoints")]
    public async Task<IActionResult> RecordWaypoint(
        [FromServices] IValidator<RecordWaypointCommand> validator,
        [FromRoute] Guid id,
        [FromBody] RecordWaypointCommand command,
        CancellationToken cancellationToken)
    {
        if (command.ShipmentId != Guid.Empty && command.ShipmentId != id) return BadRequest(new { message = "Shipment ID does not match the route." });
        if (!await ShippingProfileAccess.CanReadShipment(_context, User, id, cancellationToken)) return NotFound();
        if (command.ShipmentId != id && command.ShipmentId == Guid.Empty)
        {
            command = command with { ShipmentId = id };
        }

        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var result = await _bus.InvokeAsync<WaypointResponse>(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Confirms successful parcel delivery with recipient proof and timestamps.
    /// </summary>
    /// <param name="validator">Validator for deliver command.</param>
    /// <param name="id">The shipment unique identifier.</param>
    /// <param name="command">Delivery confirmation notes.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Shipment marked as delivered.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost("{id}/deliver")]
    public async Task<IActionResult> DeliverShipment(
        [FromServices] IValidator<DeliverShipmentCommand> validator,
        [FromRoute] Guid id,
        [FromBody] DeliverShipmentCommand command,
        CancellationToken cancellationToken)
    {
        if (command.ShipmentId != Guid.Empty && command.ShipmentId != id) return BadRequest(new { message = "Shipment ID does not match the route." });
        if (!await ShippingProfileAccess.CanReadShipment(_context, User, id, cancellationToken)) return NotFound();
        if (command.ShipmentId != id && command.ShipmentId == Guid.Empty)
        {
            command = command with { ShipmentId = id };
        }

        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        try
        {
            var result = await _bus.InvokeAsync<ShipmentResponse>(command, cancellationToken);
            return Ok(ShippingProfileAccess.IsDriver(User) ? result with { DeliveryVerificationCode = string.Empty } : result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Subscribes to real-time Server-Sent Events (SSE) streaming of courier GPS waypoints for a specific shipment.
    /// </summary>
    /// <param name="trackingNumber">The unique tracking code (e.g. OE-BR-XXXXXXXXX).</param>
    /// <param name="broadcastService">The tracking broadcast service.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Continuous stream of text/event-stream telemetry updates.</response>
    [HttpGet("{trackingNumber}/stream")]
    [Produces("text/event-stream")]
    public async Task StreamShipmentTelemetry(
        [FromRoute] string trackingNumber,
        [FromServices] ITrackingBroadcastService broadcastService,
        CancellationToken cancellationToken)
    {
        if (!await ShippingProfileAccess.CanReadTracking(_context, User, trackingNumber, cancellationToken))
        { Response.StatusCode = StatusCodes.Status404NotFound; return; }
        Response.Headers.ContentType = "text/event-stream";
        Response.Headers.CacheControl = "no-cache";
        Response.Headers.Connection = "keep-alive";

        await foreach (var waypoint in broadcastService.SubscribeToStreamAsync(trackingNumber, cancellationToken))
        {
            var json = JsonSerializer.Serialize(waypoint);
            await Response.WriteAsync($"data: {json}\n\n", cancellationToken);
            await Response.Body.FlushAsync(cancellationToken);
        }
    }

    /// <summary>
    /// Retrieves current shipment tracking state, current location, and full route waypoint history.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="trackingNumber">The unique tracking code (e.g. OE-BR-XXXXXXXXX).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Shipment tracking details returned.</response>
    /// <response code="404">Shipment tracking number not found.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet("{trackingNumber}")]
    public async Task<IActionResult> GetTracking(
        [FromServices] IValidator<GetShipmentTrackingQuery> validator,
        [FromRoute] string trackingNumber,
        CancellationToken cancellationToken)
    {
        if (!await ShippingProfileAccess.CanReadTracking(_context, User, trackingNumber, cancellationToken)) return NotFound();
        var query = new GetShipmentTrackingQuery { TrackingNumber = trackingNumber };
        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var result = await _bus.InvokeAsync<ShipmentTrackingResponse?>(query, cancellationToken);
        if (result is null)
            return NotFound(new { message = $"Tracking number {trackingNumber} not found." });

        return Ok(ShippingProfileAccess.IsDriver(User) ? result with { DeliveryVerificationCode = string.Empty } : result);
    }

    /// <summary>
    /// Submits a physical DANFE or NF-e document scan to OCR and SEFAZ domain rules to approve or hold shipment intake.
    /// </summary>
    /// <param name="validator">Validator for fiscal intake command.</param>
    /// <param name="id">The shipment unique identifier.</param>
    /// <param name="command">Fiscal intake payload containing the raw or base64 DANFE text / OCR payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Fiscal intake verified and status updated.</response>
    /// <response code="400">Validation failure or invalid operation.</response>
    [HttpPost("{id}/fiscal-intake")]
    public async Task<IActionResult> VerifyFiscalIntake(
        [FromServices] IValidator<VerifyShipmentFiscalIntakeCommand> validator,
        [FromRoute] Guid id,
        [FromBody] VerifyShipmentFiscalIntakeCommand command,
        CancellationToken cancellationToken)
    {
        if (command.ShipmentId != id && command.ShipmentId == Guid.Empty)
        {
            command = command with { ShipmentId = id };
        }

        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        try
        {
            var result = await _bus.InvokeAsync<FiscalIntakeResponse>(command, cancellationToken);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Records a delivery failure attempt (recipient absent, address not found, etc.) and transitions parcel to failure or return to sender.
    /// </summary>
    /// <param name="validator">Validator for failure command.</param>
    /// <param name="id">The shipment unique identifier.</param>
    /// <param name="command">Failure payload with reason code, notes, and optional proof photo.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Delivery attempt failure recorded.</response>
    /// <response code="400">Validation failure or invalid operation.</response>
    [HttpPost("{id}/failure")]
    public async Task<IActionResult> RecordDeliveryFailure(
        [FromServices] IValidator<RecordDeliveryFailureCommand> validator,
        [FromRoute] Guid id,
        [FromBody] RecordDeliveryFailureCommand command,
        CancellationToken cancellationToken)
    {
        if (command.ShipmentId != id && command.ShipmentId == Guid.Empty)
        {
            command = command with { ShipmentId = id };
        }

        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        try
        {
            var result = await _bus.InvokeAsync<ShipmentResponse>(command, cancellationToken);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
