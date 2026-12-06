using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shipping.Domain.Contracts.Http.Models;

namespace Core.Modules.Shipping.Domain.Contracts.Services;

/// <summary>
/// Lightweight telemetry ingestion contract for intermittent mobile networks using MQTT protocol.
/// </summary>
public interface IMqttCourierTelemetryService
{
    Task<WaypointResponse> ProcessMqttTelemetryAsync(Guid shipmentId, double latitude, double longitude, double? speed, double? heading, CancellationToken cancellationToken = default);
}
