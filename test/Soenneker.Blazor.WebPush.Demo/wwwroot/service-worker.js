importScripts("./_content/Soenneker.Blazor.WebPush/js/webpush-worker.js");

self.addEventListener("push", event => SoennekerWebPush.show(event, "Web Push demo"));
self.addEventListener("notificationclick", SoennekerWebPush.click);
