namespace MauiFrame.Core.Abstractions;

/// <summary>
/// Abstracts Shell navigation so ViewModels never reference Shell directly.
/// Replace with any implementation (mock, deep link router, etc.) via DI.
/// </summary>
public interface INavigationService
{
    /// <summary>Navigate to a registered Shell route.</summary>
    Task NavigateToAsync(string route, IDictionary<string, object>? parameters = null, bool animate = true);

    /// <summary>Navigate back one level in the Shell stack.</summary>
    Task NavigateBackAsync(bool animate = true);

    /// <summary>Navigate back passing query parameters to the receiving page.</summary>
    Task NavigateBackAsync(IDictionary<string, object> parameters, bool animate = true);

    /// <summary>Navigate to the root/home route, clearing the back stack.</summary>
    Task NavigateToRootAsync(bool animate = true);

    /// <summary>Current route URI — useful for conditional navigation logic.</summary>
    string? CurrentRoute { get; }
}
