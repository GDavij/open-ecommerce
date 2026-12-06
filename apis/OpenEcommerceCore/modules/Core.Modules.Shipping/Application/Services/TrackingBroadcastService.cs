using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Core.Modules.Shipping.API.Hubs;
using Core.Modules.Shipping.Domain.Contracts.Http.Models;
using Core.Modules.Shipping.Domain.Contracts.Services;
using Microsoft.AspNetCore.SignalR;

namespace Core.Modules.Shipping.Application.Services;

public class TrackingBroadcastService : ITrackingBroadcastService
{
    private readonly IHubContext<TrackingHub> _hubContext;
    private static readonly ConcurrentDictionary<string, ConcurrentBag<Channel<WaypointResponse>>> SseSubscriptions = new();

    public TrackingBroadcastService(IHubContext<TrackingHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task BroadcastLocationUpdateAsync(string trackingNumber, double latitude, double longitude, double? speed, double? heading, CancellationToken cancellationToken = default)
    {
        var cleanTracking = trackingNumber.ToUpperInvariant();
        var groupName = $"shipment_{cleanTracking}";
        var now = DateTime.UtcNow;

        var waypoint = new WaypointResponse
        {
            Id = Guid.NewGuid(),
            ShipmentId = Guid.Empty,
            Latitude = latitude,
            Longitude = longitude,
            Speed = speed,
            Heading = heading,
            RecordedAt = now
        };

        // 1. WebSocket / SignalR broadcast
        await _hubContext.Clients.Group(groupName).SendAsync("LocationUpdated", new
        {
            trackingNumber = cleanTracking,
            latitude,
            longitude,
            speed,
            heading,
            timestamp = now
        }, cancellationToken);

        // 2. Server-Sent Events (SSE) broadcast
        if (SseSubscriptions.TryGetValue(cleanTracking, out var channels))
        {
            foreach (var ch in channels)
            {
                ch.Writer.TryWrite(waypoint);
            }
        }
    }

    public async Task BroadcastStatusChangedAsync(string trackingNumber, string newStatus, CancellationToken cancellationToken = default)
    {
        var cleanTracking = trackingNumber.ToUpperInvariant();
        var groupName = $"shipment_{cleanTracking}";
        await _hubContext.Clients.Group(groupName).SendAsync("StatusChanged", new
        {
            trackingNumber = cleanTracking,
            newStatus,
            timestamp = DateTime.UtcNow
        }, cancellationToken);
    }

    public async IAsyncEnumerable<WaypointResponse> SubscribeToStreamAsync(string trackingNumber, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var cleanTracking = trackingNumber.ToUpperInvariant();
        var channel = Channel.CreateUnbounded<WaypointResponse>(new UnboundedChannelOptions
        {
            SingleWriter = false,
            SingleReader = true
        });

        var bag = SseSubscriptions.GetOrAdd(cleanTracking, _ => new ConcurrentBag<Channel<WaypointResponse>>());
        bag.Add(channel);

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                WaypointResponse item;
                try
                {
                    item = await channel.Reader.ReadAsync(cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }

                yield return item;
            }
        }
        finally
        {
            channel.Writer.TryComplete();
        }
    }
}
