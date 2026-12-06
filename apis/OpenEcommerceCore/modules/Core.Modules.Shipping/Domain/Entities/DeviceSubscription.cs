using System;

namespace Core.Modules.Shipping.Domain.Entities;

public sealed class DeviceSubscription
{
    public Guid Id { get; private set; }
    public string Endpoint { get; private set; } = string.Empty;
    public string P256dh { get; private set; } = string.Empty;
    public string Auth { get; private set; } = string.Empty;
    public string TrackingNumber { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    private DeviceSubscription() { }

    public static DeviceSubscription Register(string endpoint, string p256dh, string auth, string trackingNumber)
    {
        return new DeviceSubscription
        {
            Id = Guid.NewGuid(),
            Endpoint = endpoint.Trim(),
            P256dh = p256dh.Trim(),
            Auth = auth.Trim(),
            TrackingNumber = trackingNumber.Trim().ToUpperInvariant(),
            CreatedAt = DateTime.UtcNow
        };
    }

    public void RefreshKeys(string p256dh, string auth)
    {
        P256dh = p256dh.Trim();
        Auth = auth.Trim();
    }
}
