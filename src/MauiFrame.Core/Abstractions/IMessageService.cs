namespace MauiFrame.Core.Abstractions;

/// <summary>
/// Abstracts user-facing notifications so ViewModels stay testable.
/// The default implementation uses MAUI alerts and CommunityToolkit toasts.
/// Replace with a snackbar, custom dialog, or mock in tests.
/// </summary>
public interface IMessageService
{
    /// <summary>Show a simple informational alert.</summary>
    Task ShowAlertAsync(string title, string message, string cancel = "OK");

    /// <summary>Show a yes/no confirmation dialog. Returns true if accepted.</summary>
    Task<bool> ShowConfirmAsync(
        string title,
        string message,
        string accept = "Yes",
        string cancel = "No");

    /// <summary>Show a brief, non-blocking toast notification.</summary>
    Task ShowToastAsync(string message, ToastDuration duration = ToastDuration.Short);
}

/// <summary>Controls how long a toast remains visible.</summary>
public enum ToastDuration
{
    Short,
    Long
}
