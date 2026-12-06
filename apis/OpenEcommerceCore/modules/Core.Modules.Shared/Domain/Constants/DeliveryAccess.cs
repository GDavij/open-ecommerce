using System.Security.Claims;

namespace Core.Modules.Shared.Domain.Constants;

/// <summary>
/// Delivery authority belongs to Driver and LogisticsManager; Administrator is administrative only.
/// </summary>
public static class DeliveryAccess
{
    public static bool Allows(ClaimsPrincipal user) =>
        !user.IsInRole(BuiltInRoles.Administrator) && (user.IsInRole(BuiltInRoles.LogisticsManager) ||
        user.IsInRole(BuiltInRoles.Driver) ||
        user.HasClaim("scope", AuthPolicies.ShippingDeliver));
}
