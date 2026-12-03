using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shipping.Domain.Contracts.Http.Models;

namespace Core.Modules.Shipping.Domain.Contracts.Services;

public interface ITrackingBroadcastService
{
    Task BroadcastLocationUpdateAsync(string trackingNumber, double latitude, double longitude, double? speed, double? heading, CancellationToken cancellationToken = default);
    Task BroadcastStatusChangedAsync(string trackingNumber, string newStatus, CancellationToken cancellationToken = default);
    IAsyncEnumerable<WaypointResponse> SubscribeToStreamAsync(string trackingNumber, CancellationToken cancellationToken);
}
