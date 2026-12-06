using System;
using System.Collections.Generic;

namespace Core.Modules.Shared.Developer;

public record ApiKeyInfo(
    string Id,
    string TenantId,
    string Name,
    string KeyMasked,
    string KeyHash,
    List<string> Scopes,
    DateTime CreatedAt,
    DateTime? LastUsedAt,
    bool IsActive);

public record WebhookEndpointInfo(
    string Id,
    string TenantId,
    string Url,
    string Secret,
    List<string> SubscribedEvents,
    bool IsActive,
    DateTime CreatedAt);

public record WebhookDeliveryLog(
    string Id,
    string WebhookEndpointId,
    string Event,
    int StatusCode,
    string PayloadJson,
    string SignatureSha256,
    int DurationMs,
    DateTime Timestamp,
    string? ErrorMessage);
