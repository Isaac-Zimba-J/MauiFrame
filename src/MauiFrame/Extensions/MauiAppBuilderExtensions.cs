using Microsoft.Extensions.DependencyInjection.Extensions;
using MauiFrame.Configuration;
using MauiFrame.Core.Abstractions;
using MauiFrame.Core.Configuration;
using MauiFrame.Dispatching;
using MauiFrame.ErrorHandling;
using MauiFrame.Messaging;
using MauiFrame.Navigation;
using MauiFrame.Platform;
using Microsoft.Extensions.DependencyInjection;

namespace MauiFrame.Extensions;

/// <summary>
/// Extension methods for IServiceCollection and MauiAppBuilder.
///
/// Usage in MauiProgram.cs:
///   builder.Services.AddMauiFrame();                     // defaults
///   builder.Services.AddMauiFrame(options => { ... });   // customised
///
/// Then in your MAUI app project, register the MAUI-specific bridge:
///   builder.Services.AddSingleton&lt;IShellNavigationContext, MauiShellNavigationContext&gt;();
///
/// The MauiShellNavigationContext implementation is provided in
/// samples/MauiFrame.Sample/Platform/MauiShellNavigationContext.cs
/// Copy it into your app project (it references Shell.Current).
/// </summary>
public static class MauiFrameServiceExtensions
{
    /// <summary>
    /// Registers all MauiFrame core services with sensible defaults.
    /// Call this from MauiProgram.cs: builder.Services.AddMauiFrame()
    /// </summary>
    public static IServiceCollection AddMauiFrame(
        this IServiceCollection services,
        Action<MauiFrameOptions>? configure = null)
    {
        var options = new MauiFrameOptions();
        configure?.Invoke(options);

        // Options available to any service via DI
        services.AddSingleton(options);
        services.AddSingleton<MauiFrameCoreOptions>(options);

        // Core services — all replaceable
        services.AddSingleton(typeof(IErrorHandler),   options.ErrorHandlerType);
        services.AddSingleton(typeof(INavigationService), options.NavigationServiceType);
        services.AddSingleton(typeof(IMessageService),  options.MessageServiceType);
        services.AddSingleton(typeof(IToastService),    options.ToastServiceType);

        // Platform bridges — register stubs by default.
        // Consumer MUST register real implementations for MAUI builds:
        //   services.AddSingleton<IShellNavigationContext, MauiShellNavigationContext>();
        //   services.AddSingleton<IMainThreadDispatcher, MauiMainThreadDispatcher>();
        services.TryAddSingleton<IShellNavigationContext, StubShellNavigationContext>();
        services.TryAddSingleton<IMainThreadDispatcher, DirectMainThreadDispatcher>();

        return services;
    }
}

// Ensure TryAddSingleton is available
// Microsoft.Extensions.DependencyInjection.Extensions is included via FrameworkReference
