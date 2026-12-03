using System.Security.Claims;
using Core.Modules.Shared.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Core.API.Security;

public static class WorkspaceAccessRules
{
    public static bool IsSuiteActor(ClaimsPrincipal user) => KeycloakAccessToken.SuiteTokenEnabled
        && user.HasClaim("test_suite", "true") && user.IsInRole("TestOperator");

    public static bool HasScope(ClaimsPrincipal user, string scope) => user.FindAll("scope")
        .SelectMany(c => c.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Contains(scope);

    public static bool AllowsPolicy(ClaimsPrincipal user, string policy)
    {
        if (IsSuiteActor(user)) return true;
        var roles = policy switch
        {
            AuthPolicies.PlatformOperate => new[] { BuiltInRoles.Administrator },
            AuthPolicies.DashboardRead => new[] { BuiltInRoles.Executive },
            AuthPolicies.StockManage => new[] { BuiltInRoles.StockManager },
            AuthPolicies.StockRead => new[] { BuiltInRoles.StockManager, BuiltInRoles.CustomerManager },
            AuthPolicies.HumanResourcesManage => new[] { BuiltInRoles.HRManager },
            AuthPolicies.CustomersManage or AuthPolicies.OrderingCheckout => new[] { BuiltInRoles.CustomerManager },
            AuthPolicies.FinanceAuthorize => new[] { BuiltInRoles.FinanceManager },
            AuthPolicies.AuditRead => new[] { BuiltInRoles.Auditor },
            AuthPolicies.ShippingManage => new[] { BuiltInRoles.LogisticsManager, BuiltInRoles.Driver },
            AuthPolicies.ShippingDeliver => new[] { BuiltInRoles.LogisticsManager, BuiltInRoles.Driver },
            AuthPolicies.CourierRosterManage => new[] { BuiltInRoles.HRManager, BuiltInRoles.LogisticsManager },
            AuthPolicies.ProcurementRead => new[] { BuiltInRoles.StockManager, BuiltInRoles.FinanceManager },
            AuthPolicies.InvoicingManage => new[] { BuiltInRoles.FiscalManager },
            AuthPolicies.StorefrontShop => new[] { BuiltInRoles.Customer },
            AuthPolicies.BillingManage => new[] { BuiltInRoles.BillingManager },
            AuthPolicies.DeveloperManage => new[] { BuiltInRoles.Developer },
            AuthPolicies.TenantContext => BuiltInRoles.All.ToArray(),
            _ => Array.Empty<string>()
        };
        if (user.IsInRole(BuiltInRoles.Administrator) && policy is not AuthPolicies.PlatformOperate and not AuthPolicies.TenantContext)
            return false;
        return roles.Any(user.IsInRole) || (!BuiltInRoles.All.Any(user.IsInRole) && HasScope(user, policy));
    }

    public static bool Boundary(ClaimsPrincipal user, object? resource)
    {
        if (IsSuiteActor(user)) return true;
        var http = resource as HttpContext ?? (resource as AuthorizationFilterContext)?.HttpContext;
        if (http is null) return user.Identity?.IsAuthenticated == true;
        var path = http.Request.Path.Value?.ToLowerInvariant() ?? "";
        var read = HttpMethods.IsGet(http.Request.Method);
        if (HttpMethods.IsPost(http.Request.Method) && new[] { "/api/user-access/v1/clients/session", "/api/user-access/v1/clients/signup", "/api/user-access/v1/collaborators/session" }.Contains(path)) return true;
        if (user.Identity?.IsAuthenticated != true) return false;
        if (path == "/api/system/v1/tenants/current" && read) return true;
        if (!path.StartsWith("/api/") && !path.StartsWith("/hubs/")) return true;
        if (user.IsInRole(BuiltInRoles.Administrator))
            return path.StartsWith("/api/system/") || path.StartsWith("/api/user-access/");
        if (user.IsInRole(BuiltInRoles.Executive)) return read && path.StartsWith("/api/dashboard/");
        if (user.IsInRole(BuiltInRoles.StockManager) && (path.StartsWith("/api/stock/") || path.StartsWith("/api/showcase/v1/restock-orders"))) return true;
        if (user.IsInRole(BuiltInRoles.FinanceManager) && (path.StartsWith("/api/finance/") || read && path == "/api/showcase/v1/restock-orders")) return true;
        if (user.IsInRole(BuiltInRoles.HRManager) && (path.StartsWith("/api/human-resources/") || new[] {"/api/showcase/v1/staff", "/api/showcase/v1/contracts", "/api/showcase/v1/applications"}.Contains(path) || path.StartsWith("/api/showcase/v1/couriers"))) return true;
        if (user.IsInRole(BuiltInRoles.LogisticsManager) && (path.StartsWith("/api/shipping/") || path.StartsWith("/api/showcase/v1/couriers") || path.StartsWith("/hubs/tracking"))) return true;
        if (user.IsInRole(BuiltInRoles.Driver))
            return path.StartsWith("/hubs/tracking") || read && (path.StartsWith("/api/shipping/v1/shipments") || path.StartsWith("/api/shipping/v1/manifests"))
                || HttpMethods.IsPost(http.Request.Method) && (path.StartsWith("/api/shipping/v1/shipments/") && (path.EndsWith("/waypoints") || path.EndsWith("/deliver"))
                    || path.StartsWith("/api/shipping/v1/manifests/") && path.Contains("/stops/") && path.EndsWith("/complete"));
        if (user.IsInRole(BuiltInRoles.CustomerManager) && (path.StartsWith("/api/ordering/") || path.StartsWith("/api/customers/") || read && path == "/api/stock/v1/catalog")) return true;
        if (user.IsInRole(BuiltInRoles.FiscalManager) && path.StartsWith("/api/invoicing/")) return true;
        if (user.IsInRole(BuiltInRoles.Customer) && path.StartsWith("/api/storefront/")) return true;
        if (user.IsInRole(BuiltInRoles.BillingManager) && path.StartsWith("/api/saas/")) return true;
        if (user.IsInRole(BuiltInRoles.Developer) && path.StartsWith("/api/developer/")) return true;
        if (user.IsInRole(BuiltInRoles.Auditor) && read && path.StartsWith("/api/audit/")) return true;
        if (BuiltInRoles.All.Any(user.IsInRole)) return false;
        // External service identities may use standard scopes without a human workspace role.
        return new[] { ("/api/stock/", AuthPolicies.StockManage), ("/api/stock/", AuthPolicies.StockRead),
            ("/api/ordering/", AuthPolicies.OrderingCheckout), ("/api/finance/", AuthPolicies.FinanceAuthorize),
            ("/api/human-resources/", AuthPolicies.HumanResourcesManage), ("/api/shipping/", AuthPolicies.ShippingManage),
            ("/api/invoicing/", AuthPolicies.InvoicingManage), ("/api/audit/", AuthPolicies.AuditRead),
            ("/api/system/", AuthPolicies.PlatformOperate), ("/api/customers/", AuthPolicies.CustomersManage) }
            .Any(entry => path.StartsWith(entry.Item1) && (entry.Item2 != AuthPolicies.StockRead || read) && HasScope(user, entry.Item2));
    }

    public static void Configure(Microsoft.AspNetCore.Authorization.AuthorizationOptions options)
    {
        options.AddPolicy(AuthPolicies.AccountSession, policy => policy.RequireAuthenticatedUser());
        options.AddPolicy(AuthPolicies.ProfileBoundary, policy => policy.RequireAssertion(ctx => Boundary(ctx.User, ctx.Resource)));
        foreach (var policyName in new[] { AuthPolicies.PlatformOperate, AuthPolicies.DashboardRead, AuthPolicies.StockManage,
            AuthPolicies.StockRead, AuthPolicies.HumanResourcesManage, AuthPolicies.CustomersManage, AuthPolicies.OrderingCheckout,
            AuthPolicies.FinanceAuthorize, AuthPolicies.AuditRead, AuthPolicies.ShippingManage, AuthPolicies.ShippingDeliver,
            AuthPolicies.CourierRosterManage, AuthPolicies.ProcurementRead, AuthPolicies.InvoicingManage,
            AuthPolicies.StorefrontShop, AuthPolicies.BillingManage, AuthPolicies.DeveloperManage, AuthPolicies.TenantContext })
        {
            var name = policyName;
            options.AddPolicy(name, policy => policy.RequireAuthenticatedUser()
                .RequireAssertion(ctx => AllowsPolicy(ctx.User, name) && Boundary(ctx.User, ctx.Resource)));
        }
    }
}
