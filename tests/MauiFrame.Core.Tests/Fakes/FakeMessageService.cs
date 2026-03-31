using MauiFrame.Core.Abstractions;

namespace MauiFrame.Core.Tests.Fakes;

/// <summary>
/// Records all message calls for assertion in tests.
/// Configurable confirm response via ConfirmResult.
/// </summary>
public class FakeMessageService : IMessageService
{
    public record AlertCall(string Title, string Message);
    public record ConfirmCall(string Title, string Message);
    public record ToastCall(string Message);

    public List<AlertCall> Alerts { get; } = [];
    public List<ConfirmCall> Confirms { get; } = [];
    public List<ToastCall> Toasts { get; } = [];

    /// <summary>Controls what ShowConfirmAsync returns. Default: true.</summary>
    public bool ConfirmResult { get; set; } = true;

    public Task ShowAlertAsync(string title, string message, string cancel = "OK")
    {
        Alerts.Add(new AlertCall(title, message));
        return Task.CompletedTask;
    }

    public Task<bool> ShowConfirmAsync(string title, string message, string accept = "Yes", string cancel = "No")
    {
        Confirms.Add(new ConfirmCall(title, message));
        return Task.FromResult(ConfirmResult);
    }

    public Task ShowToastAsync(string message, ToastDuration duration = ToastDuration.Short)
    {
        Toasts.Add(new ToastCall(message));
        return Task.CompletedTask;
    }
}
