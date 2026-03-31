using MauiFrame.Core.Abstractions;
using Microsoft.Extensions.Logging;

namespace MauiFrame.Platform;

/// <summary>
/// Stub IShellNavigationContext that logs calls without touching Shell.
/// Registered by default when AddMauiFrame() is called so the app compiles.
/// Replace with MauiShellNavigationContext in your MAUI app project.
/// </summary>
public sealed class StubShellNavigationContext : IShellNavigationContext
{
    private readonly ILogger<StubShellNavigationContext> _logger;
    private string _currentRoute = "//";

    public StubShellNavigationContext(ILogger<StubShellNavigationContext> logger)
        => _logger = logger;

    public Task GoToAsync(string route, bool animate, IDictionary<string, object>? parameters = null)
    {
        _logger.LogInformation("[Shell stub] → {Route}", route);
        _currentRoute = route;
        return Task.CompletedTask;
    }

    public string? GetCurrentRoute() => _currentRoute;

    public Task DisplayAlertAsync(string title, string message, string cancel)
    {
        _logger.LogInformation("[Alert stub] {Title}: {Message}", title, message);
        return Task.CompletedTask;
    }

    public Task<bool> DisplayConfirmAsync(string title, string message, string accept, string cancel)
    {
        _logger.LogInformation("[Confirm stub] {Title}: {Message}", title, message);
        return Task.FromResult(true);
    }
}
