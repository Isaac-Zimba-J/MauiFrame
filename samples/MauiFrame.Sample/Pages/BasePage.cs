using MauiFrame.Core.ViewModels;

namespace MauiFrame.Sample.Pages;

/// <summary>
/// Generic base ContentPage that wires ViewModel lifecycle automatically.
/// Lives in the app project because ContentPage requires the MAUI workload.
///
/// All you do in your pages:
///   public class ProductsPage : BasePage&lt;ProductListViewModel&gt;
///   {
///       public ProductsPage(ProductListViewModel vm) : base(vm)
///           => InitializeComponent();
///   }
///
/// OnAppearing  → vm.OnAppearingAsync()  → InitializeAsync or RefreshAsync
/// OnDisappearing → vm.OnDisappearingAsync() → CancellationToken cancelled
/// </summary>
public abstract class BasePage<TViewModel> : ContentPage
    where TViewModel : BaseViewModel
{
    protected TViewModel ViewModel { get; }

    protected BasePage(TViewModel viewModel)
    {
        ViewModel      = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _ = ViewModel.OnAppearingAsync(CancellationToken.None);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _ = ViewModel.OnDisappearingAsync();
    }
}
