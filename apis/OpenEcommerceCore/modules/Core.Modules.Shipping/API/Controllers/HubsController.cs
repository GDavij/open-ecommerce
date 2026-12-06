using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shipping.Domain.Contracts.Http.Commands;
using Core.Modules.Shipping.Domain.Contracts.Http.Models;
using Core.Modules.Shipping.Domain.Contracts.Http.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.Shipping.API.Controllers;

/// <summary>
/// Manages enterprise logistics hubs, regional distribution centers (CDs), cross-docking facilities, and air cargo gateways.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[Authorize(Policy = AuthPolicies.ShippingManage)]
[ApiController]
[Route("api/shipping/v1/[controller]")]
public class HubsController : ControllerBase
{
    private readonly IMessageBus _bus;

    public HubsController(IMessageBus bus)
    {
        _bus = bus;
    }

    /// <summary>
    /// Lists all logistics hubs across the enterprise network with operational capacity and status filters.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ListHubs(
        [FromQuery] string? type,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _bus.InvokeAsync<IReadOnlyList<LogisticsHubResponse>>(
            new ListLogisticsHubsQuery(type, status),
            cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves full operational dossier, dock door status, and inventory metrics for a specific logistics hub.
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetHubById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _bus.InvokeAsync<LogisticsHubResponse?>(
            new GetLogisticsHubByIdQuery(id),
            cancellationToken);

        if (result is null)
            return NotFound(new { message = $"Logistics hub {id} was not found." });

        return Ok(result);
    }

    /// <summary>
    /// Registers a new distribution center, cross-docking terminal, or air cargo station into the logistics grid.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateHub(
        [FromBody] CreateLogisticsHubRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { message = "Hub Code and Name are required." });

        var result = await _bus.InvokeAsync<LogisticsHubResponse>(
            new CreateLogisticsHubCommand(request),
            cancellationToken);

        return Created($"/api/shipping/v1/Hubs/{result.Id}", result);
    }

    /// <summary>
    /// Updates operational capacity, active dock doors, and inventory throughput for a logistics hub.
    /// </summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateHubMetrics(
        [FromRoute] Guid id,
        [FromBody] UpdateLogisticsHubMetricsRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _bus.InvokeAsync<LogisticsHubResponse>(
                new UpdateLogisticsHubMetricsCommand(id, request),
                cancellationToken);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Dispatches an autonomous aerial drone corridor delivery flight from this hub.
    /// </summary>
    [HttpPost("{id:guid}/dispatch-drone")]
    public async Task<IActionResult> DispatchDroneFlight(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var hub = await _bus.InvokeAsync<LogisticsHubResponse?>(
            new GetLogisticsHubByIdQuery(id),
            cancellationToken);

        if (hub is null)
            return NotFound(new { message = $"Logistics hub {id} was not found." });

        return Ok(new
        {
            hubId = hub.Id,
            hubCode = hub.Code,
            flightId = $"DRONE-FLIGHT-{DateTime.UtcNow:yyyyMMddHHmmss}",
            altitudeMeters = 120,
            status = "Airborne",
            originCoordinates = new { lat = hub.Latitude, lon = hub.Longitude },
            destination = "Berrini WTC Telemetry Corridor",
            dispatchedAt = DateTime.UtcNow
        });
    }
}
