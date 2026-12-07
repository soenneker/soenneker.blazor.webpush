[![](https://img.shields.io/nuget/v/soenneker.blazor.webpush.svg?style=for-the-badge)](https://www.nuget.org/packages/soenneker.blazor.webpush/)
[![](https://img.shields.io/github/actions/workflow/status/soenneker/soenneker.blazor.webpush/publish-package.yml?style=for-the-badge)](https://github.com/soenneker/soenneker.blazor.webpush/actions/workflows/publish-package.yml)
[![](https://img.shields.io/nuget/dt/soenneker.blazor.webpush.svg?style=for-the-badge)](https://www.nuget.org/packages/soenneker.blazor.webpush/)
[![](https://img.shields.io/badge/Demo-Live-blueviolet?style=for-the-badge&logo=github)](https://soenneker.github.io/soenneker.blazor.webpush)
[![](https://img.shields.io/github/actions/workflow/status/soenneker/soenneker.blazor.webpush/codeql.yml?style=for-the-badge)](https://github.com/soenneker/soenneker.blazor.webpush/actions/workflows/codeql.yml)

# ![](https://user-images.githubusercontent.com/4441470/224455560-91ed3ee7-f510-4041-a8d2-3fc093025112.png) Soenneker.Blazor.WebPush
### A Blazor library for managing browser Web Push subscriptions.

## Installation

```bash
dotnet add package Soenneker.Blazor.WebPush
```

## Setup

Register the scoped service in the interactive Blazor host.

```csharp
using Soenneker.Blazor.WebPush.Registrars;

builder.Services.AddWebPushAsScoped();
```

Serve the app over HTTPS or localhost. Register a service worker under the app base path. For a PWA with an existing worker, extend its push and click handlers. The examples below assume a classic worker script at the app root. Include the handlers in the worker used by the published app as well.

```js
importScripts("./_content/Soenneker.Blazor.WebPush/js/webpush-worker.js");

self.addEventListener("push", event => SoennekerWebPush.show(event, "Inbox"));
self.addEventListener("notificationclick", SoennekerWebPush.click);
```

The optional helper accepts JSON with `title`, `body`, `tag`, and `url`. It also displays plain text and handles empty events. Relative URLs resolve against the worker scope. Clicking a notification focuses a matching window or opens a window within that scope. Apps can supply their own handlers and payload format.

## Manage subscriptions

Inject `Soenneker.Blazor.WebPush.Abstract.IWebPush`. Call `GetStatus()` after the first interactive render to load the module and check browser support, permission, worker activation, and subscription state. This check does not prompt. Enable the opt-in control once the worker is active. Call `Subscribe` directly from its click handler. Browsers that require transient user activation may require a browser-side click handler for the permission prompt when using interactive server rendering.

```csharp
var subscription = await WebPush.Subscribe(publicVapidKey);
using var response = await http.PostAsJsonAsync("api/push/subscriptions", subscription,
    WebPushJsonContext.Default.WebPushSubscription);
response.EnsureSuccessStatusCode();
```

The example endpoint belongs to the consuming app. Authenticate it and associate the subscription with the signed-in user and browser. The endpoint and auth key are sensitive. Store them securely and keep the VAPID private key on the sending server. Accept only valid push service endpoints according to the backend's outbound request policy.

Repeated calls with the same public key return the existing subscription. Changing keys requires an explicit unsubscribe and resubscribe. Read the existing subscription with `GetSubscription()` before disabling it so the app can also remove its backend record. `Unsubscribe()` returns the browser's removal result. On sign-out, disassociate the device from the user. On the next visit, reconcile the browser subscription with the backend and retire endpoints that return HTTP 404 or 410 during delivery.

Browser operations can fail with a `JSException` when permission is dismissed or denied, the worker is unavailable, or the browser's push service fails. Refresh status before retrying. Cancellation stops the .NET caller from waiting. A browser operation that already started may still finish.
