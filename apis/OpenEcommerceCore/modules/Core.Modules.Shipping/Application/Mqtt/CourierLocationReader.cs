using System;
using System.Text.Json;

namespace Core.Modules.Shipping.Application.Mqtt;

public static class CourierLocationReader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static bool TryRead(string json, out CourierLocationDto location)
    {
        location = null!;
        if (string.IsNullOrWhiteSpace(json))
            return false;

        try
        {
            var parsed = JsonSerializer.Deserialize<CourierLocationDto>(json, JsonOptions);
            if (parsed is null || parsed.ShipmentId == Guid.Empty)
                return false;

            location = parsed;
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
