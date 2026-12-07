using System.Text.Json.Serialization;

namespace Soenneker.Blazor.WebPush;

/// <summary>A browser subscription in the Push API wire format.</summary>
/// <param name="Endpoint">The push service URL to which the application server sends messages for this subscription.</param>
/// <param name="ExpirationTime">The subscription expiration time in milliseconds since the Unix epoch, or <see langword="null"/> if the browser supplies no expiration time.</param>
/// <param name="Keys">The browser's public key and authentication secret used to encrypt push messages for this subscription.</param>
public sealed record WebPushSubscription(
    [property: JsonPropertyName("endpoint")] string Endpoint,
    [property: JsonPropertyName("expirationTime")] long? ExpirationTime,
    [property: JsonPropertyName("keys")] WebPushSubscriptionKeys Keys)
{
    public override string ToString() => nameof(WebPushSubscription);
}
