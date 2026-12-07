using System.Threading;
using System.Threading.Tasks;
using Soenneker.Blazor.WebPush.Abstract;
using Soenneker.Dtos.WebPush.Subscriptions;

namespace Soenneker.Blazor.WebPush;

public sealed class WebPush(IWebPushInterop interop) : IWebPush
{
    public ValueTask Initialize(CancellationToken cancellationToken = default) =>
        interop.Initialize(cancellationToken);

    public ValueTask<WebPushStatus> GetStatus(CancellationToken cancellationToken = default) =>
        interop.GetStatus(cancellationToken);

    public ValueTask<WebPushSubscription?> GetSubscription(CancellationToken cancellationToken = default) =>
        interop.GetSubscription(cancellationToken);

    public ValueTask<WebPushSubscription> Subscribe(string applicationServerKey, CancellationToken cancellationToken = default) =>
        interop.Subscribe(applicationServerKey, cancellationToken);

    public ValueTask<bool> Unsubscribe(CancellationToken cancellationToken = default) =>
        interop.Unsubscribe(cancellationToken);
}
