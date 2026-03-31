using MauiFrame.Core.Abstractions;
using MauiFrame.Core.ViewModels;

namespace MauiFrame.Lifecycle;

/// <summary>
/// Defines the lifecycle contract that BasePage implementations must fulfil.
/// The concrete generic class BasePage&lt;TViewModel&gt; must live in the MAUI app project
/// (where Microsoft.Maui.Controls.ContentPage is available).
/// 
/// Copy the implementation from samples/MauiFrame.Sample/Pages/BasePage.cs
/// into your app project — it is ~20 lines of boilerplate you write once.
/// 
/// Why not ship this in MauiFrame.dll?
/// MauiFrame.dll targets net10.0 (no MAUI workload required) so it can be
/// unit-tested and consumed in shared projects. ContentPage requires the MAUI
/// workload, which is only available in app projects.
/// </summary>
public interface IBasePage
{
    IViewModelBase ViewModel { get; }
}
