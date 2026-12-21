function supported() {
    return globalThis.isSecureContext === true && !!navigator.serviceWorker &&
        typeof PushManager !== "undefined" && typeof Notification !== "undefined";
}

async function registration() {
    if (!supported()) return null;
    const worker = await navigator.serviceWorker.getRegistration();
    return worker?.active ? worker : null;
}

export async function getStatus() {
    const isSupported = supported();
    const worker = await registration();
    return JSON.stringify({
        isSupported,
        permission: isSupported ? Notification.permission : "unavailable",
        hasActiveWorker: !!worker,
        isSubscribed: !!(await worker?.pushManager.getSubscription())
    });
}

function serialize(subscription) {
    const data = subscription.toJSON();
    if (!data.endpoint || !data.keys?.p256dh || !data.keys?.auth)
        throw new Error("The browser returned an incomplete push subscription.");
    return JSON.stringify(data);
}

export async function getSubscription() {
    const worker = await registration();
    const subscription = await worker?.pushManager.getSubscription();
    return subscription ? serialize(subscription) : null;
}

function decodePublicKey(value) {
    if (typeof value !== "string" || !/^[A-Za-z0-9_-]{87}=?$/.test(value))
        throw new TypeError("Expected a base64url-encoded uncompressed P-256 public key.");
    const decoded = atob(value.replace(/-/g, "+").replace(/_/g, "/"));
    const bytes = new Uint8Array(decoded.length);
    for (let i = 0; i < decoded.length; i++)
        bytes[i] = decoded.charCodeAt(i);
    if (bytes.length !== 65 || bytes[0] !== 4)
        throw new TypeError("Expected an uncompressed P-256 public key.");
    return bytes;
}

// Order mutations made by components in this page. A rejected operation must allow retries.
let lastMutation;
function mutate(operation) {
    const result = lastMutation ? lastMutation.then(operation, operation) : operation();
    lastMutation = result;
    function release() {
        if (lastMutation === result) lastMutation = undefined;
    }
    result.then(release, release);
    return result;
}

export async function subscribe(applicationServerKey) {
    const key = decodePublicKey(applicationServerKey);
    if (!supported()) throw new Error("Web Push requires a supported browser and a secure context.");
    // Request permission before yielding so browsers can associate the prompt with the click.
    return mutate(async () => {
        const permission = Notification.permission === "default" ? await Notification.requestPermission() : Notification.permission;
        if (permission !== "granted")
            throw new DOMException("Notification permission was not granted.", "NotAllowedError");
        const worker = await registration();
        if (!worker) throw new Error("Register and activate a service worker for this page before subscribing.");
        const subscription = await worker.pushManager.getSubscription();
        if (subscription) {
            const existingKey = new Uint8Array(subscription.options.applicationServerKey);
            if (existingKey.length !== key.length || !key.every((byte, i) => byte === existingKey[i]))
                throw new DOMException("The subscription uses another application server key. Unsubscribe before rotating keys.", "InvalidStateError");
            return serialize(subscription);
        }
        return serialize(await worker.pushManager.subscribe({ userVisibleOnly: true, applicationServerKey: key }));
    });
}

export function unsubscribe() {
    return mutate(async () => {
        const worker = await registration();
        const subscription = await worker?.pushManager.getSubscription();
        return subscription ? subscription.unsubscribe() : false;
    });
}
