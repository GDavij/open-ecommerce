using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;

internal static class KeycloakAccessToken
{
    public const string DefaultAuthority = "http://localhost:8085/realms/openecommerce";
    public const string DefaultAudience = "open-ecommerce-api";

    public static bool SuiteTokenEnabled =>
        string.Equals(Environment.GetEnvironmentVariable("OPEN_ECOMMERCE_TEST_TOKEN"), "true", StringComparison.OrdinalIgnoreCase);

    public static Task MapClaims(TokenValidatedContext context)
    {
        if (context.Principal?.Identity is not ClaimsIdentity identity)
            return Task.CompletedTask;

        SplitScope(identity);
        MapRealmRoles(identity);
        return Task.CompletedTask;
    }

    private static void SplitScope(ClaimsIdentity identity)
    {
        var scope = identity.FindFirst("scope")?.Value;
        if (string.IsNullOrWhiteSpace(scope) || !scope.Contains(' '))
            return;

        foreach (var value in scope.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (!identity.HasClaim("scope", value))
                identity.AddClaim(new Claim("scope", value));
        }
    }

    private static void MapRealmRoles(ClaimsIdentity identity)
    {
        var realmAccess = identity.FindFirst("realm_access")?.Value;
        if (string.IsNullOrWhiteSpace(realmAccess))
            return;

        try
        {
            using var document = JsonDocument.Parse(realmAccess);
            if (!document.RootElement.TryGetProperty("roles", out var roles) || roles.ValueKind != JsonValueKind.Array)
                return;

            foreach (var role in roles.EnumerateArray())
            {
                var name = role.GetString();
                if (!string.IsNullOrWhiteSpace(name) && !identity.HasClaim(identity.RoleClaimType, name))
                    identity.AddClaim(new Claim(identity.RoleClaimType, name));
            }
        }
        catch (JsonException)
        {
        }
    }
}
