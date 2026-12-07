using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.Blazor.WebPush.Abstract;
using Soenneker.Blazor.Utils.ModuleImport.Registrars;

namespace Soenneker.Blazor.WebPush.Registrars;

/// <summary>
/// Registration for the interop and utility services.
/// </summary>
public static class WebPushRegistrar
{
    /// <summary>
    /// Adds <see cref="IWebPushInterop"/> and <see cref="IWebPush"/> as scoped services.
    /// </summary>
    public static IServiceCollection AddWebPushAsScoped(this IServiceCollection services)
    {
        services.AddModuleImportUtilAsScoped()
                .TryAddScoped<IWebPushInterop, WebPushInterop>();

        services.TryAddScoped<IWebPush, WebPush>();

        return services;
    }
}
