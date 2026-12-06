using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shipping.Domain.Contracts.Services;
using Core.Modules.Shipping.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Core.Modules.Shipping.Infrastructure.Push;

public sealed class ShipmentStatusPushInterceptor : SaveChangesInterceptor
{
    private readonly IWebPushSender _sender;
    private readonly ILogger<ShipmentStatusPushInterceptor> _logger;
    private readonly Dictionary<DbContext, List<StatusNotice>> _pending = new();

    public ShipmentStatusPushInterceptor(
        IWebPushSender sender,
        ILogger<ShipmentStatusPushInterceptor> logger)
    {
        _sender = sender;
        _logger = logger;
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Capture(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        Capture(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        var saved = base.SavedChanges(eventData, result);
        DispatchAsync(eventData.Context, CancellationToken.None).GetAwaiter().GetResult();
        return saved;
    }

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        var saved = await base.SavedChangesAsync(eventData, result, cancellationToken);
        await DispatchAsync(eventData.Context, cancellationToken);
        return saved;
    }

    public override void SaveChangesFailed(DbContextErrorEventData eventData)
    {
        if (eventData.Context is not null)
            _pending.Remove(eventData.Context);
        base.SaveChangesFailed(eventData);
    }

    public override Task SaveChangesFailedAsync(DbContextErrorEventData eventData, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is not null)
            _pending.Remove(eventData.Context);
        return base.SaveChangesFailedAsync(eventData, cancellationToken);
    }

    private void Capture(DbContext? context)
    {
        if (context is null)
            return;

        var notices = new List<StatusNotice>();
        foreach (var entry in context.ChangeTracker.Entries<Shipment>())
        {
            if (entry.State is EntityState.Detached or EntityState.Unchanged)
                continue;

            var status = entry.Property(shipment => shipment.Status);
            var changed = entry.State == EntityState.Added || status.IsModified;
            if (!changed)
                continue;

            notices.Add(new StatusNotice(entry.Entity.TrackingNumber, entry.Entity.Status.ToString()));
        }

        _pending[context] = notices;
    }

    private async Task DispatchAsync(DbContext? context, CancellationToken cancellationToken)
    {
        if (context is null || !_pending.Remove(context, out var notices) || notices.Count == 0)
            return;

        foreach (var notice in notices)
        {
            var subscriptions = await context.Set<DeviceSubscription>()
                .AsNoTracking()
                .Where(subscription => subscription.TrackingNumber == notice.TrackingNumber)
                .ToListAsync(cancellationToken);

            foreach (var subscription in subscriptions)
            {
                try
                {
                    await _sender.SendAsync(
                        subscription.Endpoint,
                        subscription.P256dh,
                        subscription.Auth,
                        notice.TrackingNumber,
                        notice.Status,
                        cancellationToken);
                }
                catch (Exception exception)
                {
                    _logger.LogWarning(exception, "Web push was not delivered for {TrackingNumber}", notice.TrackingNumber);
                }
            }
        }
    }

    private sealed record StatusNotice(string TrackingNumber, string Status);
}

public sealed class VapidWebPushSender : IWebPushSender
{
    public const string PublicKeyName = "OpenEcommerce:WebPush:PublicKey";
    public const string PrivateKeyName = "OpenEcommerce:WebPush:PrivateKey";
    public const string SubjectName = "OpenEcommerce:WebPush:Subject";
    public const string DefaultSubject = "mailto:notifications@openecommerce.local";

    private readonly Microsoft.Extensions.Configuration.IConfiguration _configuration;
    private readonly ILogger<VapidWebPushSender> _logger;

    public VapidWebPushSender(
        Microsoft.Extensions.Configuration.IConfiguration configuration,
        ILogger<VapidWebPushSender> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendAsync(
        string endpoint,
        string p256dh,
        string auth,
        string trackingNumber,
        string status,
        CancellationToken cancellationToken = default)
    {
        var publicKey = _configuration[PublicKeyName];
        var privateKey = _configuration[PrivateKeyName];
        if (string.IsNullOrWhiteSpace(publicKey) || string.IsNullOrWhiteSpace(privateKey))
        {
            var development = VapidKeySource.DevelopmentPair();
            publicKey = development?.Public;
            privateKey = development?.Private;
        }
        if (string.IsNullOrWhiteSpace(publicKey) || string.IsNullOrWhiteSpace(privateKey))
        {
            _logger.LogDebug("Web push skipped because VAPID keys are not configured.");
            return;
        }

        var subject = _configuration[SubjectName];
        if (string.IsNullOrWhiteSpace(subject))
            subject = DefaultSubject;

        var message = JsonSerializer.Serialize(new WebPushNotice(trackingNumber, status));
        var subscription = new WebPush.PushSubscription(endpoint, p256dh, auth);
        var vapid = new WebPush.VapidDetails(subject, publicKey, privateKey);
        using var client = new WebPush.WebPushClient();
        await client.SendNotificationAsync(subscription, message, vapid);
    }

    private sealed record WebPushNotice(string TrackingNumber, string Status);
}

internal static class VapidKeySource
{
    private static readonly Lazy<(string Public, string Private)> DevelopmentKeys = new(() =>
    {
        var generated = WebPush.VapidHelper.GenerateVapidKeys();
        return (generated.PublicKey, generated.PrivateKey);
    });

    public static (string Public, string Private)? DevelopmentPair()
    {
        if (!string.Equals(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"), "Development", StringComparison.OrdinalIgnoreCase))
            return null;
        return DevelopmentKeys.Value;
    }
}
