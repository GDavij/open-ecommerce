using System;

namespace Core.Modules.Shipping.Domain.Contracts.Http.Commands;

public sealed record RegisterDeviceSubscriptionCommand
{
    public string Endpoint { get; init; } = string.Empty;
    public string P256dh { get; init; } = string.Empty;
    public string Auth { get; init; } = string.Empty;
    public string TrackingNumber { get; init; } = string.Empty;
}

public sealed record DeviceSubscriptionResponse
{
    public Guid Id { get; init; }
    public string TrackingNumber { get; init; } = string.Empty;
}

public sealed record VapidPublicKeyResponse
{
    public string PublicKey { get; init; } = string.Empty;
}
