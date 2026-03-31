namespace MauiFrame.Core.Abstractions;

/// <summary>
/// Abstracts toast/snackbar display.
/// Default implementation uses CommunityToolkit.Maui Toast.
/// Replace with a custom snackbar, Toastification, or silent stub in tests.
/// </summary>
public interface IToastService
{
    Task ShowAsync(string message, ToastDuration duration = ToastDuration.Short);
}
