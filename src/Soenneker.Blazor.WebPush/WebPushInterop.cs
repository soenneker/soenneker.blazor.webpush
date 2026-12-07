using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using Soenneker.Atomics.ValueBools;
using Soenneker.Blazor.Utils.ModuleImport.Abstract;
using Soenneker.Blazor.WebPush.Abstract;
using Soenneker.Dtos.WebPush.Subscriptions;
using Soenneker.Utils.Json;

namespace Soenneker.Blazor.WebPush;

public sealed class WebPushInterop(IModuleImportUtil modules) : IWebPushInterop
{
    private const string ModulePath = "./_content/Soenneker.Blazor.WebPush/js/webpushinterop.js";
    private ValueAtomicBool _disposed;

    private ValueTask<IJSObjectReference> Module(CancellationToken token)
    {
        ObjectDisposedException.ThrowIf(_disposed.Value, this);
        token.ThrowIfCancellationRequested();
        return modules.GetContentModuleReference(ModulePath, token);
    }

    public async ValueTask Initialize(CancellationToken cancellationToken = default) =>
        _ = await Module(cancellationToken);

    public async ValueTask<WebPushStatus> GetStatus(CancellationToken cancellationToken = default)
    {
        var module = await Module(cancellationToken);
        var json = await module.InvokeAsync<string>("getStatus", cancellationToken);
        return JsonUtil.Deserialize(json, WebPushJsonContext.Default.WebPushStatus)!;
    }

    public async ValueTask<WebPushSubscription?> GetSubscription(CancellationToken cancellationToken = default)
    {
        var module = await Module(cancellationToken);
        var json = await module.InvokeAsync<string?>("getSubscription", cancellationToken);
        return json is null ? null : JsonUtil.Deserialize(json, WebPushJsonContext.Default.WebPushSubscription);
    }

    public async ValueTask<WebPushSubscription> Subscribe(string applicationServerKey, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(applicationServerKey);
        var module = await Module(cancellationToken);
        var json = await module.InvokeAsync<string>("subscribe", cancellationToken, applicationServerKey);
        return JsonUtil.Deserialize(json, WebPushJsonContext.Default.WebPushSubscription)!;
    }

    public async ValueTask<bool> Unsubscribe(CancellationToken cancellationToken = default)
    {
        var module = await Module(cancellationToken);
        return await module.InvokeAsync<bool>("unsubscribe", cancellationToken);
    }

    public ValueTask DisposeAsync()
    {
        // The scoped module importer owns and disposes its cached reference.
        _disposed.Value = true;
        return ValueTask.CompletedTask;
    }
}
