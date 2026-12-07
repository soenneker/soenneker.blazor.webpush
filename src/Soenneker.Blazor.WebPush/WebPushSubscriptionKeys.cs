using System.Text.Json.Serialization;

namespace Soenneker.Blazor.WebPush;

/// <summary>The key material supplied by the browser for Web Push message encryption.</summary>
/// <param name="P256dh">The browser's uncompressed P-256 public key, encoded as base64url.</param>
/// <param name="Auth">The subscription's authentication secret, encoded as base64url and used in message key derivation.</param>
public sealed record WebPushSubscriptionKeys(
    [property: JsonPropertyName("p256dh")] string P256dh,
    [property: JsonPropertyName("auth")] string Auth)
{
    public override string ToString() => nameof(WebPushSubscriptionKeys);
}
