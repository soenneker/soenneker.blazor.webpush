// Import from an app-owned classic service worker. The host selects which events to delegate.
(() => {
    function destination(value) {
        const scope = new URL(self.registration.scope);
        try {
            const target = new URL(typeof value === "string" ? value : "", scope);
            if (target.origin === scope.origin && !target.username && !target.password &&
                target.pathname.startsWith(scope.pathname.endsWith("/") ? scope.pathname : scope.pathname + "/"))
                return target.href;
        } catch { /* Fall back to the app when the target is malformed. */ }
        return scope.href;
    }

    function show(event, fallbackTitle = "Notification") {
        let payload;
        if (event.data) {
            try { payload = event.data.json(); }
            catch { payload = { body: event.data.text() }; }
        }
        const title = typeof payload?.title === "string" && payload.title.trim() ? payload.title : fallbackTitle;
        const options = { data: { webPushUrl: destination(payload?.url) } };
        if (typeof payload?.body === "string") options.body = payload.body;
        if (typeof payload?.tag === "string") options.tag = payload.tag;
        event.waitUntil(self.registration.showNotification(title, options));
    }

    function click(event) {
        const url = event.notification.data?.webPushUrl;
        if (typeof url !== "string") return;
        event.notification.close();
        const target = destination(url);
        event.waitUntil((async () => {
            const windows = await self.clients.matchAll({ type: "window", includeUncontrolled: true });
            const existing = windows.find(client => client.url === target);
            if (existing) await existing.focus();
            else await self.clients.openWindow(target);
        })());
    }

    self.SoennekerWebPush = Object.freeze({ show, click });
})();
