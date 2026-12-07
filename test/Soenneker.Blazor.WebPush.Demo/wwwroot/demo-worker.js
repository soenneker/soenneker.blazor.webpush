window.waitForDemoWorker = async () => {
    if (!window.isSecureContext || !("serviceWorker" in navigator)) return;
    const registration = await navigator.serviceWorker.register(new URL("service-worker.js", document.baseURI));
    if (registration.active?.state === "activated") return;
    const worker = registration.installing ?? registration.waiting ?? registration.active;
    if (!worker) throw new Error("No service worker is available.");
    await new Promise((resolve, reject) => {
        function changed() {
            if (worker.state !== "activated" && worker.state !== "redundant") return;
            worker.removeEventListener("statechange", changed);
            if (worker.state === "activated") resolve();
            else reject(new Error("Service worker installation failed."));
        }
        worker.addEventListener("statechange", changed);
        changed();
    });
};
