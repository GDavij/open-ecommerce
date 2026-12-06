using System;
using System.Text.Json.Serialization;

namespace Core.Modules.Shipping.Application.Mqtt;

public sealed class CourierLocationDto
{
    [JsonPropertyName("shipmentId")]
    public Guid ShipmentId { get; init; }

    [JsonPropertyName("latitude")]
    public double Latitude { get; init; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; init; }

    [JsonPropertyName("speed")]
    public double? Speed { get; init; }

    [JsonPropertyName("heading")]
    public double? Heading { get; init; }
}
