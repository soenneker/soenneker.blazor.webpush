using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Soenneker.Blazor.WebPush.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Blazor.WebPush.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class WebPushTests(Host host) : HostedUnitTest(host)
{
    [Test]
    public async Task ReadsBrowserSubscriptionAndPreservesWireFormat()
    {
        const string json = """{"endpoint":"https://push.example/device","expirationTime":null,"keys":{"p256dh":"key","auth":"secret"}}""";
        var subscription = JsonSerializer.Deserialize(json, WebPushJsonContext.Default.WebPushSubscription)!;
        await Assert.That(subscription.Keys.Auth).IsEqualTo("secret");
        await Assert.That(JsonSerializer.Serialize(subscription, WebPushJsonContext.Default.WebPushSubscription)).IsEqualTo(json);
    }

    [Test]
    public async Task ReadsBrowserPermission()
    {
        const string json = """{"isSupported":true,"hasActiveWorker":true,"permission":"denied","isSubscribed":false}""";
        var status = JsonSerializer.Deserialize(json, WebPushJsonContext.Default.WebPushStatus)!;
        await Assert.That(status).IsEqualTo(new WebPushStatus(true, WebPushPermission.Denied, true, false));
    }

    [Test]
    public async Task RejectsMissingKeyBeforeBrowserInterop()
    {
        var service = Resolve<IWebPush>(true);
        await Assert.ThrowsAsync<ArgumentException>(async () => await service.Subscribe(" "));
    }

    [Test]
    public async Task HonorsCancellationBeforeModuleImport()
    {
        var service = Resolve<IWebPush>(true);
        await Assert.ThrowsAsync<OperationCanceledException>(async () => await service.GetStatus(new CancellationToken(true)));
    }
}
