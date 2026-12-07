using Soenneker.Gen.EnumValues;

namespace Soenneker.Blazor.WebPush;

/// <summary>The notification permission reported by the browser, or Unavailable when Web Push is unsupported.</summary>
[EnumValue<string>]
public partial struct WebPushPermission
{
    /// <summary>The browser or current context does not support Web Push.</summary>
    public static readonly WebPushPermission Unavailable = new("unavailable");

    /// <summary>The user has not granted or denied notification permission.</summary>
    public static readonly WebPushPermission Default = new("default");

    /// <summary>The browser allows this origin to display notifications.</summary>
    public static readonly WebPushPermission Granted = new("granted");

    /// <summary>The browser blocks notifications for this origin.</summary>
    public static readonly WebPushPermission Denied = new("denied");
}
