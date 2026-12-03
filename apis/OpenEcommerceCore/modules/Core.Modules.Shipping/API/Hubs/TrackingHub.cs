using System.Threading.Tasks;
using Core.Modules.Shipping.Infrastructure.Persistence;
using Microsoft.AspNetCore.SignalR;

namespace Core.Modules.Shipping.API.Hubs;

public class TrackingHub : Hub
{
    private readonly IShippingContext _context;
    public TrackingHub(IShippingContext context) => _context = context;
    public async Task JoinShipmentTracking(string trackingNumber)
    {
        if (Context.User is null || !await ShippingProfileAccess.CanReadTracking(_context, Context.User, trackingNumber, Context.ConnectionAborted))
            throw new HubException("Shipment is not assigned to this courier.");
        await Groups.AddToGroupAsync(Context.ConnectionId, $"shipment_{trackingNumber.ToUpperInvariant()}");
    }

    public async Task LeaveShipmentTracking(string trackingNumber)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"shipment_{trackingNumber.ToUpperInvariant()}");
    }
}
