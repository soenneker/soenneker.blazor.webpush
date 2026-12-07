using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Soenneker.Blazor.WebPush;

// The JSON source generator cannot discover a converter emitted by another generator in the same compilation.
internal sealed class WebPushPermissionConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert) => typeToConvert == typeof(WebPushPermission);

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) => new WebPushPermissionJsonConverter();
}
