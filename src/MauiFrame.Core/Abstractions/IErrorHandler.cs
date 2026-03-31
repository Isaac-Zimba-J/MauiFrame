namespace MauiFrame.Core.Abstractions;

/// <summary>
/// Pipeline hook for cross-cutting error handling.
///
/// Return TRUE  → error fully handled; BaseViewModel suppresses UI error state.
/// Return FALSE → error not handled; BaseViewModel sets HasError + shows alert.
///
/// Use this to plug in Sentry, Firebase Crashlytics, AppCenter, custom logging,
/// or silent handling for specific exception types — without touching BaseViewModel.
/// </summary>
public interface IErrorHandler
{
    Task<bool> HandleAsync(Exception exception, string? context = null, CancellationToken cancellationToken = default);
}
