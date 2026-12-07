using System.Text.Json.Serialization;

namespace Soenneker.Blazor.WebPush;

/// <summary>A browser subscription in the Push API wire format. ExpirationTime is Unix milliseconds when supplied.</summary>
public sealed record WebPushSubscription(
    [property: JsonPropertyName("endpoint")] string Endpoint,
    [property: JsonPropertyName("expirationTime")] long? ExpirationTime,
    [property: JsonPropertyName("keys")] WebPushSubscriptionKeys Keys)
{
    public override string ToString() => nameof(WebPushSubscription);
}
