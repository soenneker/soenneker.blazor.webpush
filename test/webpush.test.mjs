import assert from "node:assert/strict";
import test from "node:test";
import { readFile } from "node:fs/promises";
import { runInNewContext } from "node:vm";

const assets = new URL("../src/Soenneker.Blazor.WebPush/wwwroot/js/", import.meta.url);
const source = await readFile(new URL("webpushinterop.js", assets), "utf8");
const api = await import("data:text/javascript;base64," + Buffer.from(source).toString("base64"));
const workerSource = await readFile(new URL("webpush-worker.js", assets), "utf8");
const key = Buffer.alloc(65, 4).toString("base64url");
const data = { endpoint: "https://example.test/token", expirationTime: null, keys: { p256dh: "abc", auth: "xyz" } };

function browser() {
    let current = null;
    const manager = {
        creations: 0,
        async getSubscription() { return current; },
        async subscribe(options) {
            assert.equal(options.userVisibleOnly, true);
            this.creations++;
            current = {
                options, toJSON: () => data,
                async unsubscribe() { current = null; return true; }
            };
            return current;
        }
    };
    globalThis.Notification = { permission: "granted" };
    globalThis.PushManager = class {};
    globalThis.isSecureContext = true;
    const registration = { active: {}, pushManager: manager };
    Object.defineProperty(globalThis, "navigator", { configurable: true, value: {
        serviceWorker: { getRegistration: async () => registration }
    } });
    return { manager, registration };
}

test("reads state without prompting, including unsupported and missing worker", async () => {
    const { registration } = browser();
    Notification.permission = "default";
    assert.deepEqual(JSON.parse(await api.getStatus()), {
        isSupported: true, hasActiveWorker: true, permission: "default", isSubscribed: false
    });
    registration.active = null;
    assert.equal(JSON.parse(await api.getStatus()).hasActiveWorker, false);
    globalThis.isSecureContext = false;
    assert.equal(JSON.parse(await api.getStatus()).permission, "unavailable");
    assert.equal(await api.getSubscription(), null);
    assert.equal(await api.unsubscribe(), false);
});

test("concurrent enables reuse the subscription, reject conflicting keys and allow removal", async () => {
    const { manager } = browser();
    const result = await Promise.all([api.subscribe(key), api.subscribe(key)]);
    assert.equal(manager.creations, 1);
    assert.deepEqual(JSON.parse(result[0]), data);
    assert.equal(result[0], result[1]);
    const rotated = Buffer.alloc(65, 5);
    rotated[0] = 4;
    await assert.rejects(api.subscribe(rotated.toString("base64url")), { name: "InvalidStateError" });
    assert.equal(await api.getSubscription(), result[0]);
    assert.equal(await api.unsubscribe(), true);
    assert.equal(await api.unsubscribe(), false);
});

test("rejects malformed keys before prompting, and recovers after a dismissed prompt", async () => {
    browser();
    Notification.permission = "default";
    let prompted = false;
    Notification.requestPermission = () => { prompted = true; return Promise.resolve("default"); };
    await assert.rejects(api.subscribe("invalid"), TypeError);
    assert.equal(prompted, false);
    const subscribing = api.subscribe(key);
    assert.equal(prompted, true);
    await assert.rejects(subscribing, { name: "NotAllowedError" });
    Notification.permission = "granted";
    assert.deepEqual(JSON.parse(await api.subscribe(key)), data);
});

test("ordered subscribe and unsubscribe leave the final requested state", async () => {
    browser();
    await Promise.all([api.subscribe(key), api.unsubscribe(), api.subscribe(key)]);
    assert.equal(JSON.parse(await api.getStatus()).isSubscribed, true);
});

test("worker displays fallback text and restricts destinations to the app", async () => {
    const scope = "https://example.test/app/";
    let displayed, pending, opened, focused = false;
    const self = {
        registration: { scope, async showNotification(title, options) { displayed = { title, options }; } },
        clients: { matchAll: async () => [], openWindow: async url => { opened = url; } }
    };
    runInNewContext(workerSource, { self, URL });
    const event = { waitUntil(promise) { pending = promise; } };
    self.SoennekerWebPush.show(event, "Inbox");
    await pending;
    assert.equal(displayed.title, "Inbox");
    self.SoennekerWebPush.show({ ...event, data: { json() { throw Error(); }, text: () => "New mail" } });
    await pending;
    assert.equal(displayed.options.body, "New mail");
    for (const url of ["https://other.test", "../outside", "javascript:alert(1)", "https://user@example.test/app/"]) {
        self.SoennekerWebPush.show({ ...event, data: { json: () => ({ url }) } });
        await pending;
        assert.equal(displayed.options.data.webPushUrl, scope);
    }
    self.SoennekerWebPush.click({ ...event, notification: { close() {}, data: { webPushUrl: "//other.test" } } });
    await pending;
    assert.equal(opened, scope);
    self.clients.matchAll = async () => [{ url: scope + "inbox", async focus() { focused = true; } }];
    self.SoennekerWebPush.click({ ...event, notification: { close() {}, data: { webPushUrl: "inbox" } } });
    await pending;
    assert.equal(focused, true);
});
