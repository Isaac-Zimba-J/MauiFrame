namespace MauiFrame.Core.Abstractions;

/// <summary>
/// Defines the lifecycle hooks called by BasePage to synchronize
/// ViewModel state with page visibility.
/// Decoupled from Page so any host (test, shell, window) can drive it.
/// </summary>
public interface IViewModelLifecycle
{
    /// <summary>
    /// Called when the associated page appears.
    /// Fires InitializeAsync on first call, RefreshAsync on subsequent calls.
    /// </summary>
    Task OnAppearingAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Called when the associated page disappears.
    /// Cancels any in-flight operations started during appearance.
    /// </summary>
    Task OnDisappearingAsync();
}
