using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shipping.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Shipping.Infrastructure.Persistence;

public interface IShippingContext
{
    DbSet<Shipment> Shipments { get; set; }
    DbSet<Waypoint> Waypoints { get; set; }
    DbSet<Courier> Couriers { get; set; }
    DbSet<DeliveryManifest> DeliveryManifests { get; set; }
    DbSet<DeliveryManifestStop> DeliveryManifestStops { get; set; }
    DbSet<LogisticsHub> LogisticsHubs { get; set; }
    DbSet<DeviceSubscription> DeviceSubscriptions { get; set; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
