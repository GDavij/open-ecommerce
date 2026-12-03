using System;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shipping.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Shipping.API;

public static class ShippingProfileAccess
{
    public static bool IsDriver(ClaimsPrincipal user) => user.IsInRole(BuiltInRoles.Driver);
    public static Guid? CourierId(ClaimsPrincipal user) => Guid.TryParse(user.FindFirst("courier_id")?.Value, out var id) && id != Guid.Empty ? id : null;
    public static Task<bool> CanReadShipment(IShippingContext context, ClaimsPrincipal user, Guid id, CancellationToken ct) =>
        !IsDriver(user) ? Task.FromResult(true) : CourierId(user) == null ? Task.FromResult(false) : context.Shipments.AnyAsync(s => s.Id == id && s.CourierId == CourierId(user), ct);
    public static Task<bool> CanReadTracking(IShippingContext context, ClaimsPrincipal user, string tracking, CancellationToken ct) =>
        !IsDriver(user) ? Task.FromResult(true) : CourierId(user) == null ? Task.FromResult(false) : context.Shipments.AnyAsync(s => s.TrackingNumber == tracking && s.CourierId == CourierId(user), ct);
}
