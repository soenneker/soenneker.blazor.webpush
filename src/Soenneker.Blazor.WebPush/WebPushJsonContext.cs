using Soenneker.Dtos.WebPush.Subscriptions;
using System.Text.Json.Serialization;

namespace Soenneker.Blazor.WebPush;

[JsonSourceGenerationOptions(Converters = [typeof(WebPushPermissionConverterFactory)], PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(WebPushSubscription))]
[JsonSerializable(typeof(WebPushStatus))]
public partial class WebPushJsonContext : JsonSerializerContext
{
}
