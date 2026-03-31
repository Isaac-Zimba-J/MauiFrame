using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using MauiFrame.Core.Abstractions;

namespace MauiFrame.Sample.Platform;

/// <summary>
/// Real IToastService using CommunityToolkit.Maui Toast.
/// Register in MauiProgram.cs:
///   builder.Services.AddSingleton&lt;IToastService, MauiToastService&gt;();
/// </summary>
public sealed class MauiToastService : IToastService
{
    public Task ShowAsync(string message, ToastDuration duration = ToastDuration.Short)
    {
        var d = duration == ToastDuration.Long
            ? CommunityToolkit.Maui.Core.ToastDuration.Long
            : CommunityToolkit.Maui.Core.ToastDuration.Short;

        return MainThread.InvokeOnMainThreadAsync(async () =>
            await Toast.Make(message, d).Show());
    }
}
