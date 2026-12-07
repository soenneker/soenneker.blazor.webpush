using Soenneker.Gen.EnumValues;

namespace Soenneker.Blazor.WebPush;

/// <summary>The notification permission reported by the browser, or Unavailable when Web Push is unsupported.</summary>
[EnumValue<string>]
public partial struct WebPushPermission
{
    public static readonly WebPushPermission Unavailable = new("unavailable");
    public static readonly WebPushPermission Default = new("default");
    public static readonly WebPushPermission Granted = new("granted");
    public static readonly WebPushPermission Denied = new("denied");
}
