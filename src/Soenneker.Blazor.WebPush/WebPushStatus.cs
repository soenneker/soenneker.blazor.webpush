namespace Soenneker.Blazor.WebPush;

public sealed record WebPushStatus(bool IsSupported, WebPushPermission Permission, bool HasActiveWorker, bool IsSubscribed);
