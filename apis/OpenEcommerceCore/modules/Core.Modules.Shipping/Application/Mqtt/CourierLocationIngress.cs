using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shipping.Domain.Contracts.Services;

namespace Core.Modules.Shipping.Application.Mqtt;

public sealed class CourierLocationIngress
{
    private readonly IMqttCourierTelemetryService _telemetry;

    public CourierLocationIngress(IMqttCourierTelemetryService telemetry)
    {
        _telemetry = telemetry;
    }

    public async Task ApplyAsync(string json, CancellationToken cancellationToken = default)
    {
        if (!CourierLocationReader.TryRead(json, out var location))
            return;

        await _telemetry.ProcessMqttTelemetryAsync(
            location.ShipmentId,
            location.Latitude,
            location.Longitude,
            location.Speed,
            location.Heading,
            cancellationToken);
    }
}
