using System;
using System.Collections.Generic;

namespace Core.Modules.Shared.MultiTenancy;

public enum ESaasPlanTier
{
    Starter,
    Professional,
    Enterprise
}

public enum ETenantStatus
{
    Active,
    Trial,
    Suspended
}

public record TenantInfo(
    string Id,
    string Name,
    string Slug,
    ESaasPlanTier PlanTier,
    ETenantStatus Status,
    string? CustomDomain,
    int MaxMonthlyShipments,
    int MaxLogisticsHubs,
    bool Enable3dDigitalTwin,
    bool EnableCustomWebhooks,
    DateTime CreatedAt,
    string ContactEmail);

public interface ITenantContext
{
    TenantInfo CurrentTenant { get; }
    void SetCurrentTenant(string tenantId);
    IReadOnlyList<TenantInfo> AvailableTenants { get; }
    TenantInfo CreateTenant(string name, string slug, ESaasPlanTier planTier, string? customDomain, string contactEmail);
    TenantInfo? UpdateTenant(string id, string name, string? customDomain, string contactEmail, ESaasPlanTier? planTier);
    TenantInfo? SetTenantStatus(string id, ETenantStatus status);
}

public class TenantContext : ITenantContext
{
    private readonly object _sync = new();
    private readonly List<TenantInfo> _tenants = new()
    {
        new TenantInfo(
            Id: "tenant-local",
            Name: "Local workspace",
            Slug: "local",
            PlanTier: ESaasPlanTier.Starter,
            Status: ETenantStatus.Active,
            CustomDomain: null,
            MaxMonthlyShipments: 0,
            MaxLogisticsHubs: 0,
            Enable3dDigitalTwin: false,
            EnableCustomWebhooks: false,
            CreatedAt: DateTime.UnixEpoch,
            ContactEmail: ""
        )
    };

    private TenantInfo _currentTenant;

    public TenantContext()
    {
        _currentTenant = _tenants[0];
    }

    public TenantInfo CurrentTenant
    {
        get { lock (_sync) return _currentTenant; }
    }

    public IReadOnlyList<TenantInfo> AvailableTenants
    {
        get { lock (_sync) return _tenants.ToList().AsReadOnly(); }
    }

    public void SetCurrentTenant(string tenantId)
    {
        lock (_sync)
        {
            var found = FindLocked(tenantId);
            if (found != null)
            {
                _currentTenant = found;
            }
        }
    }

    public TenantInfo CreateTenant(string name, string slug, ESaasPlanTier planTier, string? customDomain, string contactEmail)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Workspace name is required.", nameof(name));
        if (string.IsNullOrWhiteSpace(slug))
            throw new ArgumentException("Workspace slug is required.", nameof(slug));

        var normalizedSlug = slug.Trim().ToLowerInvariant();
        lock (_sync)
        {
            if (_tenants.Any(t => string.Equals(t.Slug, normalizedSlug, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Workspace slug '{normalizedSlug}' already exists.");

            var tenant = new TenantInfo(
                Id: $"tenant-{normalizedSlug}",
                Name: name.Trim(),
                Slug: normalizedSlug,
                PlanTier: planTier,
                Status: ETenantStatus.Active,
                CustomDomain: string.IsNullOrWhiteSpace(customDomain) ? null : customDomain.Trim(),
                MaxMonthlyShipments: planTier == ESaasPlanTier.Enterprise ? 50000 : planTier == ESaasPlanTier.Professional ? 2500 : 150,
                MaxLogisticsHubs: planTier == ESaasPlanTier.Enterprise ? 20 : planTier == ESaasPlanTier.Professional ? 5 : 1,
                Enable3dDigitalTwin: planTier != ESaasPlanTier.Starter,
                EnableCustomWebhooks: planTier != ESaasPlanTier.Starter,
                CreatedAt: DateTime.UtcNow,
                ContactEmail: contactEmail?.Trim() ?? string.Empty);

            _tenants.Add(tenant);
            return tenant;
        }
    }

    public TenantInfo? UpdateTenant(string id, string name, string? customDomain, string contactEmail, ESaasPlanTier? planTier)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Workspace name is required.", nameof(name));

        lock (_sync)
        {
            var index = FindIndexLocked(id);
            if (index < 0) return null;

            var existing = _tenants[index];
            var nextTier = planTier ?? existing.PlanTier;
            var updated = existing with
            {
                Name = name.Trim(),
                CustomDomain = string.IsNullOrWhiteSpace(customDomain) ? null : customDomain.Trim(),
                ContactEmail = contactEmail?.Trim() ?? string.Empty,
                PlanTier = nextTier,
                MaxMonthlyShipments = nextTier == ESaasPlanTier.Enterprise ? 50000 : nextTier == ESaasPlanTier.Professional ? 2500 : existing.MaxMonthlyShipments,
                MaxLogisticsHubs = nextTier == ESaasPlanTier.Enterprise ? 20 : nextTier == ESaasPlanTier.Professional ? 5 : existing.MaxLogisticsHubs,
                Enable3dDigitalTwin = nextTier != ESaasPlanTier.Starter,
                EnableCustomWebhooks = nextTier != ESaasPlanTier.Starter
            };

            _tenants[index] = updated;
            if (_currentTenant.Id == updated.Id)
                _currentTenant = updated;

            return updated;
        }
    }

    public TenantInfo? SetTenantStatus(string id, ETenantStatus status)
    {
        lock (_sync)
        {
            var index = FindIndexLocked(id);
            if (index < 0) return null;

            var updated = _tenants[index] with { Status = status };
            _tenants[index] = updated;
            if (_currentTenant.Id == updated.Id)
                _currentTenant = updated;

            return updated;
        }
    }

    private TenantInfo? FindLocked(string tenantId) =>
        _tenants.Find(t =>
            string.Equals(t.Id, tenantId, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(t.Slug, tenantId, StringComparison.OrdinalIgnoreCase));

    private int FindIndexLocked(string tenantId) =>
        _tenants.FindIndex(t =>
            string.Equals(t.Id, tenantId, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(t.Slug, tenantId, StringComparison.OrdinalIgnoreCase));
}
