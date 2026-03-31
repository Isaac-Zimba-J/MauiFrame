using MauiFrame.Core.Abstractions;
using Microsoft.Extensions.Logging;

namespace MauiFrame.Messaging;

/// <summary>
/// IMessageService backed by IShellNavigationContext (for alerts) and IToastService.
/// Zero compile-time MAUI dependency.
/// </summary>
public sealed class AlertMessageService : IMessageService
{
    private readonly IShellNavigationContext _shell;
    private readonly IToastService _toast;
    private readonly ILogger<AlertMessageService> _logger;

    public AlertMessageService(
        IShellNavigationContext shell,
        IToastService toast,
        ILogger<AlertMessageService> logger)
    {
        _shell  = shell;
        _toast  = toast;
        _logger = logger;
    }

    public Task ShowAlertAsync(string title, string message, string cancel = "OK")
    {
        _logger.LogDebug("Alert: {Title}", title);
        return _shell.DisplayAlertAsync(title, message, cancel);
    }

    public Task<bool> ShowConfirmAsync(
        string title, string message,
        string accept = "Yes", string cancel = "No")
    {
        _logger.LogDebug("Confirm: {Title}", title);
        return _shell.DisplayConfirmAsync(title, message, accept, cancel);
    }

    public Task ShowToastAsync(string message, ToastDuration duration = ToastDuration.Short)
    {
        _logger.LogDebug("Toast: {Message}", message);
        return _toast.ShowAsync(message, duration);
    }
}
