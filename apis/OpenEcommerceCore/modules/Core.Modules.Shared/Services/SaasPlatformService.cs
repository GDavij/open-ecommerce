using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Core.Modules.Shared.Developer;
using Core.Modules.Shared.MultiTenancy;

namespace Core.Modules.Shared.Services;

public record SaasPlanDefinition(
    ESaasPlanTier Tier,
    string Name,
    decimal MonthlyPriceBrl,
    int MaxShipments,
    int MaxHubs,
    bool Enable3dMap,
    bool EnableWebhooks,
    bool DedicatedSla,
    List<string> HighlightFeatures);

public record SaasSubscriptionStatus(
    TenantInfo Tenant,
    SaasPlanDefinition Plan,
    int CurrentMonthShipments,
    int CurrentMonthInvoices,
    int ActiveHubsCount,
    int TotalApiRequests,
    decimal MonthlyRecurringRevenueBrl,
    DateTime NextBillingDate);

public record ShippingQuoteRequest(
    string DestinationCep,
    string DestinationState,
    decimal TotalWeightKg,
    decimal TotalDeclaredValueBrl);

public record CarrierRateQuote(
    string CarrierName,
    string CarrierKey,
    string ServiceType,
    decimal ShippingPriceBrl,
    int EstimatedDeliveryDays,
    string EstimatedDeliveryDate,
    bool IsRecommended);

public record StorefrontCheckoutRequest(
    string CustomerName,
    string CustomerEmail,
    string CustomerCpf,
    string Street,
    string Neighborhood,
    string City,
    string State,
    string Cep,
    string CarrierKey,
    decimal ShippingCostBrl,
    List<StorefrontCartItem> Items,
    string PaymentMethod); // "PIX", "CREDIT_CARD", "BOLETO"

public record StorefrontCartItem(
    string ProductId,
    string ProductName,
    string Sku,
    decimal UnitPriceBrl,
    int Quantity);

public record StorefrontCheckoutResponse(
    string OrderId,
    string OrderNumber,
    string TrackingNumber,
    string NfeAccessKey,
    decimal SubtotalBrl,
    decimal ShippingBrl,
    decimal TotalBrl,
    string Status,
    string PixQrCode,
    string EstimatedDeliveryDate,
    DateTime CreatedAt);

public interface ISaasPlatformService
{
    // Tenancy
    IReadOnlyList<TenantInfo> GetTenants();
    TenantInfo GetCurrentTenant();
    TenantInfo SwitchTenant(string tenantId);
    TenantInfo CreateTenant(string name, string slug, ESaasPlanTier planTier, string? customDomain, string contactEmail);
    TenantInfo? UpdateTenant(string id, string name, string? customDomain, string contactEmail, ESaasPlanTier? planTier);
    TenantInfo? SetTenantStatus(string id, ETenantStatus status);

    // Subscriptions
    SaasSubscriptionStatus GetSubscriptionStatus();
    SaasSubscriptionStatus UpgradePlan(ESaasPlanTier newTier);
    IReadOnlyList<SaasPlanDefinition> GetPlans();

    // Developer API Keys
    IReadOnlyList<ApiKeyInfo> GetApiKeys();
    (ApiKeyInfo KeyInfo, string RawSecret) CreateApiKey(string name, List<string> scopes);
    bool RevokeApiKey(string id);

    // Developer Webhooks
    IReadOnlyList<WebhookEndpointInfo> GetWebhooks();
    WebhookEndpointInfo CreateWebhook(string url, List<string> events);
    bool DeleteWebhook(string id);
    WebhookDeliveryLog DispatchTestWebhook(string webhookId, string eventName);
    IReadOnlyList<WebhookDeliveryLog> GetDeliveryLogs(string webhookId);

    // Storefront Shipping Quote. Checkout is persisted by StorefrontCheckoutOrchestrator.
    IReadOnlyList<CarrierRateQuote> CalculateShippingQuotes(ShippingQuoteRequest request);
}

public class SaasPlatformService : ISaasPlatformService
{
    private readonly ITenantContext _tenantContext;
    private readonly ConcurrentDictionary<string, List<ApiKeyInfo>> _apiKeys = new();
    private readonly ConcurrentDictionary<string, List<WebhookEndpointInfo>> _webhooks = new();
    private readonly ConcurrentDictionary<string, List<WebhookDeliveryLog>> _deliveryLogs = new();

    private static readonly List<SaasPlanDefinition> _plans = new()
    {
        new SaasPlanDefinition(
            Tier: ESaasPlanTier.Starter,
            Name: "Starter Retail",
            MonthlyPriceBrl: 299.00m,
            MaxShipments: 150,
            MaxHubs: 1,
            Enable3dMap: false,
            EnableWebhooks: false,
            DedicatedSla: false,
            HighlightFeatures: new() { "150 Shipments/month", "1 Distribution Hub", "Standard 2D Map", "SEFAZ Basic NF-e", "Community SLA" }
        ),
        new SaasPlanDefinition(
            Tier: ESaasPlanTier.Professional,
            Name: "Professional Logistics",
            MonthlyPriceBrl: 1290.00m,
            MaxShipments: 2500,
            MaxHubs: 5,
            Enable3dMap: true,
            EnableWebhooks: true,
            DedicatedSla: false,
            HighlightFeatures: new() { "2,500 Shipments/month", "5 Regional Hubs", "3D Digital Twin Map", "Automated Webhooks + HMAC", "Interstate DIFAL Matrix" }
        ),
        new SaasPlanDefinition(
            Tier: ESaasPlanTier.Enterprise,
            Name: "Enterprise Omnichannel",
            MonthlyPriceBrl: 4890.00m,
            MaxShipments: 50000,
            MaxHubs: 20,
            Enable3dMap: true,
            EnableWebhooks: true,
            DedicatedSla: true,
            HighlightFeatures: new() { "50,000 Shipments/month", "Unlimited Multi-DC Hubs", "3D Spatial + Drone Mesh", "Dedicated 99.99% SLA", "Custom SEFAZ Certificates" }
        )
    };

    public SaasPlatformService(ITenantContext tenantContext)
    {
        _tenantContext = tenantContext;
    }

    public IReadOnlyList<TenantInfo> GetTenants() => _tenantContext.AvailableTenants;

    public TenantInfo GetCurrentTenant() => _tenantContext.CurrentTenant;

    public TenantInfo SwitchTenant(string tenantId)
    {
        _tenantContext.SetCurrentTenant(tenantId);
        return _tenantContext.CurrentTenant;
    }

    public TenantInfo CreateTenant(string name, string slug, ESaasPlanTier planTier, string? customDomain, string contactEmail)
        => _tenantContext.CreateTenant(name, slug, planTier, customDomain, contactEmail);

    public TenantInfo? UpdateTenant(string id, string name, string? customDomain, string contactEmail, ESaasPlanTier? planTier)
        => _tenantContext.UpdateTenant(id, name, customDomain, contactEmail, planTier);

    public TenantInfo? SetTenantStatus(string id, ETenantStatus status)
        => _tenantContext.SetTenantStatus(id, status);

    public SaasSubscriptionStatus GetSubscriptionStatus()
    {
        var tenant = _tenantContext.CurrentTenant;
        var plan = _plans.First(p => p.Tier == tenant.PlanTier);

        return new SaasSubscriptionStatus(
            Tenant: tenant,
            Plan: plan,
            CurrentMonthShipments: 0,
            CurrentMonthInvoices: 0,
            ActiveHubsCount: 0,
            TotalApiRequests: 0,
            MonthlyRecurringRevenueBrl: 0,
            NextBillingDate: DateTime.UnixEpoch
        );
    }

    public SaasSubscriptionStatus UpgradePlan(ESaasPlanTier newTier)
    {
        var current = _tenantContext.CurrentTenant;
        var plan = _plans.First(p => p.Tier == newTier);
        
        // Update in-place
        var updated = current with
        {
            PlanTier = newTier,
            MaxMonthlyShipments = plan.MaxShipments,
            MaxLogisticsHubs = plan.MaxHubs,
            Enable3dDigitalTwin = plan.Enable3dMap,
            EnableCustomWebhooks = plan.EnableWebhooks
        };

        // Re-register
        _tenantContext.SetCurrentTenant(updated.Id);
        return GetSubscriptionStatus();
    }

    public IReadOnlyList<SaasPlanDefinition> GetPlans() => _plans.AsReadOnly();

    public IReadOnlyList<ApiKeyInfo> GetApiKeys()
    {
        var tenantId = _tenantContext.CurrentTenant.Id;
        return _apiKeys.GetOrAdd(tenantId, _ => new List<ApiKeyInfo>()).AsReadOnly();
    }

    public (ApiKeyInfo KeyInfo, string RawSecret) CreateApiKey(string name, List<string> scopes)
    {
        var tenantId = _tenantContext.CurrentTenant.Id;
        var randomHex = Guid.NewGuid().ToString("N").Substring(0, 16);
        var rawKey = $"sk_live_{randomHex}";
        var last4 = randomHex.Substring(randomHex.Length - 4);
        var masked = $"sk_live_••••••••{last4}";

        using var sha = SHA256.Create();
        var hashBytes = sha.ComputeHash(Encoding.UTF8.GetBytes(rawKey));
        var keyHash = Convert.ToHexString(hashBytes);

        var keyInfo = new ApiKeyInfo(
            Id: $"key-{Guid.NewGuid():N}".Substring(0, 10),
            TenantId: tenantId,
            Name: name,
            KeyMasked: masked,
            KeyHash: keyHash,
            Scopes: scopes,
            CreatedAt: DateTime.UtcNow,
            LastUsedAt: null,
            IsActive: true
        );

        var list = _apiKeys.GetOrAdd(tenantId, _ => new List<ApiKeyInfo>());
        list.Insert(0, keyInfo);

        return (keyInfo, rawKey);
    }

    public bool RevokeApiKey(string id)
    {
        var tenantId = _tenantContext.CurrentTenant.Id;
        if (_apiKeys.TryGetValue(tenantId, out var list))
        {
            var idx = list.FindIndex(k => k.Id == id);
            if (idx >= 0)
            {
                list[idx] = list[idx] with { IsActive = false };
                return true;
            }
        }
        return false;
    }

    public IReadOnlyList<WebhookEndpointInfo> GetWebhooks()
    {
        var tenantId = _tenantContext.CurrentTenant.Id;
        return _webhooks.GetOrAdd(tenantId, _ => new List<WebhookEndpointInfo>()).AsReadOnly();
    }

    public WebhookEndpointInfo CreateWebhook(string url, List<string> events)
    {
        var tenantId = _tenantContext.CurrentTenant.Id;
        var secret = $"whsec_live_{Guid.NewGuid():N}".Substring(0, 24);

        var webhook = new WebhookEndpointInfo(
            Id: $"wh-{Guid.NewGuid():N}".Substring(0, 8),
            TenantId: tenantId,
            Url: url,
            Secret: secret,
            SubscribedEvents: events,
            IsActive: true,
            CreatedAt: DateTime.UtcNow
        );

        var list = _webhooks.GetOrAdd(tenantId, _ => new List<WebhookEndpointInfo>());
        list.Insert(0, webhook);

        return webhook;
    }

    public bool DeleteWebhook(string id)
    {
        var tenantId = _tenantContext.CurrentTenant.Id;
        if (_webhooks.TryGetValue(tenantId, out var list))
        {
            return list.RemoveAll(w => w.Id == id) > 0;
        }
        return false;
    }

    public WebhookDeliveryLog DispatchTestWebhook(string webhookId, string eventName)
    {
        var payload = JsonSerializer.Serialize(new { @event = eventName });
        var log = new WebhookDeliveryLog(
            Id: $"log-{Guid.NewGuid():N}".Substring(0, 10),
            WebhookEndpointId: webhookId,
            Event: eventName,
            StatusCode: 0,
            PayloadJson: payload,
            SignatureSha256: string.Empty,
            DurationMs: 0,
            Timestamp: DateTime.UtcNow,
            ErrorMessage: "Webhook was not delivered. No outbound call is configured."
        );

        var logs = _deliveryLogs.GetOrAdd(webhookId, _ => new List<WebhookDeliveryLog>());
        logs.Insert(0, log);

        return log;
    }

    public IReadOnlyList<WebhookDeliveryLog> GetDeliveryLogs(string webhookId)
    {
        return _deliveryLogs.GetOrAdd(webhookId, _ => new List<WebhookDeliveryLog>()).AsReadOnly();
    }

    public IReadOnlyList<CarrierRateQuote> CalculateShippingQuotes(ShippingQuoteRequest request)
    {
        var isSp = string.Equals(request.DestinationState, "SP", StringComparison.OrdinalIgnoreCase);
        var baseWeightFactor = (double)request.TotalWeightKg * 4.5;

        return new List<CarrierRateQuote>
        {
            new CarrierRateQuote(
                CarrierName: "Loggi Express Direct",
                CarrierKey: "loggi",
                ServiceType: "Same-Day / Next-Day Priority",
                ShippingPriceBrl: Math.Round((decimal)(isSp ? 28.50 + baseWeightFactor : 42.00 + baseWeightFactor), 2),
                EstimatedDeliveryDays: isSp ? 1 : 2,
                EstimatedDeliveryDate: DateTime.UtcNow.AddDays(isSp ? 1 : 2).ToString("dd/MM/yyyy"),
                IsRecommended: true
            ),
            new CarrierRateQuote(
                CarrierName: "Total Express SP Priority",
                CarrierKey: "total",
                ServiceType: "Standard Road Logistics",
                ShippingPriceBrl: Math.Round((decimal)(isSp ? 19.90 + (baseWeightFactor * 0.8) : 29.50 + (baseWeightFactor * 0.8)), 2),
                EstimatedDeliveryDays: isSp ? 2 : 4,
                EstimatedDeliveryDate: DateTime.UtcNow.AddDays(isSp ? 2 : 4).ToString("dd/MM/yyyy"),
                IsRecommended: false
            ),
            new CarrierRateQuote(
                CarrierName: "Sequoia Cargo Intermodal",
                CarrierKey: "sequoia",
                ServiceType: "Heavy Freight & Volume Logistics",
                ShippingPriceBrl: Math.Round((decimal)(isSp ? 16.20 + (baseWeightFactor * 0.6) : 24.80 + (baseWeightFactor * 0.6)), 2),
                EstimatedDeliveryDays: isSp ? 3 : 5,
                EstimatedDeliveryDate: DateTime.UtcNow.AddDays(isSp ? 3 : 5).ToString("dd/MM/yyyy"),
                IsRecommended: false
            ),
            new CarrierRateQuote(
                CarrierName: "Correios Sedex Nacional",
                CarrierKey: "correios_sedex",
                ServiceType: "Federal Postal Express",
                ShippingPriceBrl: Math.Round((decimal)(isSp ? 34.00 + (baseWeightFactor * 1.1) : 58.00 + (baseWeightFactor * 1.1)), 2),
                EstimatedDeliveryDays: isSp ? 1 : 3,
                EstimatedDeliveryDate: DateTime.UtcNow.AddDays(isSp ? 1 : 3).ToString("dd/MM/yyyy"),
                IsRecommended: false
            )
        };
    }

}
