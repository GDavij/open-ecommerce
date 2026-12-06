using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.UserAccess.Domain.Contracts.Providers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Core.Modules.UserAccess.Infrastructure.Providers;

/// <summary>
/// Synchronizes account activation and realm role assignments with Keycloak Admin REST API
/// when <c>KeycloakAdmin:Enabled</c> is set to <c>true</c>.
/// </summary>
public sealed class KeycloakAdminGateway : IIdentityProviderAdminGateway
{
    private static readonly HttpClient SharedHttp = new() { Timeout = TimeSpan.FromSeconds(10) };

    private readonly IConfiguration _configuration;
    private readonly ILogger<KeycloakAdminGateway> _logger;

    public KeycloakAdminGateway(
        IConfiguration configuration,
        ILogger<KeycloakAdminGateway> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    private bool IsEnabled =>
        string.Equals(_configuration["KeycloakAdmin:Enabled"], "true", StringComparison.OrdinalIgnoreCase);

    public async Task SyncUserStatusAsync(
        string email,
        bool active,
        CancellationToken cancellationToken = default)
    {
        if (!IsEnabled || string.IsNullOrWhiteSpace(email))
            return;

        try
        {
            var (baseUrl, realm, token) = await AuthenticateAsync(cancellationToken);
            if (token is null) return;

            var userId = await FindUserIdByEmailAsync(baseUrl, realm, token, email, cancellationToken);
            if (userId is null) return;

            using var req = new HttpRequestMessage(HttpMethod.Put, $"{baseUrl}/admin/realms/{realm}/users/{userId}")
            {
                Content = JsonContent.Create(new { enabled = active })
            };
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var res = await SharedHttp.SendAsync(req, cancellationToken);
            if (!res.IsSuccessStatusCode)
            {
                _logger.LogWarning("Keycloak status sync failed for {Email}: HTTP {Status}", email, (int)res.StatusCode);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Keycloak status sync skipped for {Email}", email);
        }
    }

    public async Task SyncUserRoleAsync(
        string email,
        string? role,
        CancellationToken cancellationToken = default)
    {
        if (!IsEnabled || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(role))
            return;

        try
        {
            var (baseUrl, realm, token) = await AuthenticateAsync(cancellationToken);
            if (token is null) return;

            var userId = await FindUserIdByEmailAsync(baseUrl, realm, token, email, cancellationToken);
            if (userId is null) return;

            using var roleReq = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl}/admin/realms/{realm}/roles/{Uri.EscapeDataString(role)}");
            roleReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var roleRes = await SharedHttp.SendAsync(roleReq, cancellationToken);
            if (!roleRes.IsSuccessStatusCode) return;

            var roleRep = await roleRes.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: cancellationToken);
            using var assignReq = new HttpRequestMessage(
                HttpMethod.Post,
                $"{baseUrl}/admin/realms/{realm}/users/{userId}/role-mappings/realm")
            {
                Content = JsonContent.Create(new[] { roleRep })
            };
            assignReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var assignRes = await SharedHttp.SendAsync(assignReq, cancellationToken);
            if (!assignRes.IsSuccessStatusCode)
            {
                _logger.LogWarning("Keycloak role sync failed for {Email} ({Role}): HTTP {Status}", email, role, (int)assignRes.StatusCode);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Keycloak role sync skipped for {Email}", email);
        }
    }

    private async Task<(string BaseUrl, string Realm, string? Token)> AuthenticateAsync(CancellationToken ct)
    {
        var baseUrl = (_configuration["KeycloakAdmin:BaseUrl"] ?? "http://localhost:8085").TrimEnd('/');
        var realm = _configuration["KeycloakAdmin:Realm"] ?? "openecommerce";
        var username = _configuration["KeycloakAdmin:Username"] ?? "admin";
        var password = _configuration["KeycloakAdmin:Password"] ?? "admin";

        using var req = new HttpRequestMessage(
            HttpMethod.Post,
            $"{baseUrl}/realms/master/protocol/openid-connect/token")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["client_id"] = "admin-cli",
                ["username"] = username,
                ["password"] = password,
                ["grant_type"] = "password",
            })
        };

        using var res = await SharedHttp.SendAsync(req, ct);
        if (!res.IsSuccessStatusCode) return (baseUrl, realm, null);

        var json = await res.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);
        return (baseUrl, realm, json.TryGetProperty("access_token", out var tok) ? tok.GetString() : null);
    }

    private static async Task<string?> FindUserIdByEmailAsync(
        string baseUrl,
        string realm,
        string token,
        string email,
        CancellationToken ct)
    {
        using var req = new HttpRequestMessage(
            HttpMethod.Get,
            $"{baseUrl}/admin/realms/{realm}/users?email={Uri.EscapeDataString(email)}&exact=true");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var res = await SharedHttp.SendAsync(req, ct);
        if (!res.IsSuccessStatusCode) return null;

        var users = await res.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);
        if (users.ValueKind != JsonValueKind.Array || users.GetArrayLength() == 0) return null;

        return users[0].TryGetProperty("id", out var id) ? id.GetString() : null;
    }
}
