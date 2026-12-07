using System.Text.Json.Serialization;

namespace Soenneker.Blazor.WebPush;

public sealed record WebPushSubscriptionKeys(
    [property: JsonPropertyName("p256dh")] string P256dh,
    [property: JsonPropertyName("auth")] string Auth)
{
    public override string ToString() => nameof(WebPushSubscriptionKeys);
}
