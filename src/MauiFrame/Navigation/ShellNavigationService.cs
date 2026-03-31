using MauiFrame.Core.Abstractions;
using Microsoft.Extensions.Logging;

namespace MauiFrame.Navigation;

/// <summary>
/// INavigationService backed by IShellNavigationContext.
/// Zero compile-time MAUI dependency — Shell is accessed only at runtime
/// through the context abstraction registered by the consumer app.
/// </summary>
public sealed class ShellNavigationService : INavigationService
{
    private readonly IShellNavigationContext _shell;
    private readonly ILogger<ShellNavigationService> _logger;

    public ShellNavigationService(
        IShellNavigationContext shell,
        ILogger<ShellNavigationService> logger)
    {
        _shell  = shell;
        _logger = logger;
    }

    public string? CurrentRoute => _shell.GetCurrentRoute();

    public Task NavigateToAsync(
        string route,
        IDictionary<string, object>? parameters = null,
        bool animate = true)
    {
        _logger.LogDebug("→ {Route}", route);
        return _shell.GoToAsync(route, animate, parameters);
    }

    public Task NavigateBackAsync(bool animate = true)
    {
        _logger.LogDebug("← back");
        return _shell.GoToAsync("..", animate);
    }

    public Task NavigateBackAsync(IDictionary<string, object> parameters, bool animate = true)
    {
        _logger.LogDebug("← back with params");
        return _shell.GoToAsync("..", animate, parameters);
    }

    public Task NavigateToRootAsync(bool animate = true)
    {
        _logger.LogDebug("⌂ root");
        return _shell.GoToAsync("//", animate);
    }
}
