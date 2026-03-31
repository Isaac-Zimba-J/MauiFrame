using MauiFrame.Core.Abstractions;

namespace MauiFrame.Sample.Platform;

/// <summary>
/// Real IShellNavigationContext for a MAUI app.
/// Wraps Shell.Current and marshals all calls to the main thread.
///
/// This class lives in the APP project (not in MauiFrame.dll) because
/// it directly references Microsoft.Maui.Controls — available only where
/// the MAUI workload is installed and UseMauiApp() has been called.
///
/// Register it in MauiProgram.cs:
///   builder.Services.AddSingleton&lt;IShellNavigationContext, MauiShellNavigationContext&gt;();
/// </summary>
public sealed class MauiShellNavigationContext : IShellNavigationContext
{
    public string? GetCurrentRoute()
        => Shell.Current?.CurrentState?.Location?.ToString();

    public Task GoToAsync(string route, bool animate, IDictionary<string, object>? parameters = null)
        => MainThread.InvokeOnMainThreadAsync(async () =>
        {
            if (parameters?.Count > 0)
                await Shell.Current.GoToAsync(route, animate, parameters);
            else
                await Shell.Current.GoToAsync(route, animate);
        });

    public Task DisplayAlertAsync(string title, string message, string cancel)
        => MainThread.InvokeOnMainThreadAsync(()
            => Shell.Current.DisplayAlert(title, message, cancel));

    public Task<bool> DisplayConfirmAsync(string title, string message, string accept, string cancel)
        => MainThread.InvokeOnMainThreadAsync(()
            => Shell.Current.DisplayAlert(title, message, accept, cancel));
}
