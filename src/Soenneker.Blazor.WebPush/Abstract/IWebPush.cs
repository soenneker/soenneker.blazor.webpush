using Soenneker.Dtos.WebPush.Subscriptions;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Blazor.WebPush.Abstract;

/// <summary>Manages the current browser's Web Push subscription for the service worker controlling the page's scope.</summary>
public interface IWebPush
{
    /// <summary>Loads the browser module. Call after the component becomes interactive.</summary>
    ValueTask Initialize(CancellationToken cancellationToken = default);

    /// <summary>Reads capability, notification permission and subscription state without prompting.</summary>
    ValueTask<WebPushStatus> GetStatus(CancellationToken cancellationToken = default);

    /// <summary>Reads the current subscription. Returns null if no active registration or subscription exists.</summary>
    ValueTask<WebPushSubscription?> GetSubscription(CancellationToken cancellationToken = default);

    /// <summary>Creates or reuses a subscription using the uncompressed P-256 VAPID public key encoded as base64url. Invoke from a user gesture. A conflicting existing key is preserved and reported as an error.</summary>
    ValueTask<WebPushSubscription> Subscribe(string applicationServerKey, CancellationToken cancellationToken = default);

    /// <summary>Removes the current browser subscription. Returns false when none exists or the browser declines removal.</summary>
    ValueTask<bool> Unsubscribe(CancellationToken cancellationToken = default);
}
