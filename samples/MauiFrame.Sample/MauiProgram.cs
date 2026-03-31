using CommunityToolkit.Maui;
using MauiFrame.Core.Abstractions;
using MauiFrame.Extensions;
using MauiFrame.Sample.Pages;
using MauiFrame.Sample.Platform;
using MauiFrame.Sample.Services;
using MauiFrame.Sample.ViewModels;
using Microsoft.Extensions.Logging;

namespace MauiFrame.Sample;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf",    "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf",   "OpenSansSemibold");
            });

        // ── MauiFrame ─────────────────────────────────────────────────────────
        // One call registers INavigationService, IMessageService, IErrorHandler,
        // IToastService with their default implementations.
        builder.Services.AddMauiFrame(options =>
        {
            options.ShowErrorsToUser  = true;
            options.DefaultErrorTitle = "Oops!";
            options.InitializeOnce    = true;
            options.LogCancellations  = true;
        });

        // ── Platform bridges ──────────────────────────────────────────────────
        // These live in the app project because they reference Shell, MainThread,
        // and CommunityToolkit.Maui — all requiring the MAUI workload.
        // They OVERRIDE the stubs registered by AddMauiFrame().
        builder.Services.AddSingleton<IShellNavigationContext, MauiShellNavigationContext>();
        builder.Services.AddSingleton<IMainThreadDispatcher,   MauiMainThreadDispatcher>();
        builder.Services.AddSingleton<IToastService,           MauiToastService>();

        // ── App services ──────────────────────────────────────────────────────
        builder.Services.AddSingleton<IProductService, ProductService>();
        builder.Services.AddSingleton<ICartService,    CartService>();     // singleton: shared cart state

        // ── Shell ─────────────────────────────────────────────────────────────
        builder.Services.AddSingleton<AppShell>();

        // ── Pages & ViewModels (Transient: each page gets its own instance) ───
        builder.Services.AddTransient<ProductListPage>();
        builder.Services.AddTransient<ProductListViewModel>();

        builder.Services.AddTransient<ProductDetailPage>();
        builder.Services.AddTransient<ProductDetailViewModel>();

        builder.Services.AddTransient<CartPage>();
        builder.Services.AddTransient<CartViewModel>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
