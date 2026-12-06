using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Shipping.Domain.Contracts.Services;

/// <summary>
/// Sends one RFC 8030 Web Push message. A missing VAPID key must not throw.
/// </summary>
public interface IWebPushSender
{
    Task SendAsync(
        string endpoint,
        string p256dh,
        string auth,
        string trackingNumber,
        string status,
        CancellationToken cancellationToken = default);
}
