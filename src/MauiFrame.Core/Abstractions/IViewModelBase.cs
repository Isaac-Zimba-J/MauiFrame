namespace MauiFrame.Core.Abstractions;

/// <summary>
/// Marker interface combining all ViewModel contracts.
/// Useful for generic constraints in factory patterns or DI scanning.
/// </summary>
public interface IViewModelBase : IViewModelLifecycle
{
    bool IsBusy { get; }
    bool IsNotBusy { get; }
    bool HasError { get; }
    string? ErrorMessage { get; }
    string Title { get; set; }
}
