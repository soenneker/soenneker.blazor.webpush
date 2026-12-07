namespace Soenneker.Blazor.WebPush;

/// <summary>A snapshot of Web Push availability and subscription state for the current page.</summary>
/// <param name="IsSupported">Whether the page is in a secure context and the browser exposes the notification, push, and service worker APIs.</param>
/// <param name="Permission">The browser's notification permission, or <see cref="WebPushPermission.Unavailable"/> when Web Push is unsupported.</param>
/// <param name="HasActiveWorker">Whether the library found an active service worker registration for the current page.</param>
/// <param name="IsSubscribed">Whether that registration currently has a push subscription.</param>
public sealed record WebPushStatus(bool IsSupported, WebPushPermission Permission, bool HasActiveWorker, bool IsSubscribed);
