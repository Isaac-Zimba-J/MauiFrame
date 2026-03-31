namespace MauiFrame.Core.Abstractions;

/// <summary>
/// Abstracts the Shell navigation and display calls so MauiFrame.Core and MauiFrame
/// have zero compile-time dependency on Microsoft.Maui.Controls.Shell.
///
/// The real implementation (MauiShellNavigationContext) lives in the consumer app
/// project where Shell.Current is available. A stub and a fake are provided for
/// non-MAUI builds and tests respectively.
/// </summary>
public interface IShellNavigationContext
{
    Task GoToAsync(string route, bool animate, IDictionary<string, object>? parameters = null);
    string? GetCurrentRoute();
    Task DisplayAlertAsync(string title, string message, string cancel);
    Task<bool> DisplayConfirmAsync(string title, string message, string accept, string cancel);
}
