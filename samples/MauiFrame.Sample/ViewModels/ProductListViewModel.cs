using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiFrame.Core.Abstractions;
using MauiFrame.Core.Configuration;
using MauiFrame.Core.ViewModels;
using MauiFrame.Sample.Models;
using MauiFrame.Sample.Services;
using Microsoft.Extensions.Logging;

namespace MauiFrame.Sample.ViewModels;

/// <summary>
/// Drives the product catalogue screen.
///
/// Notice how clean this is — zero infrastructure noise.
/// InitializeAsync / RefreshAsync / ExecuteSafelyAsync handle all the
/// busy state, cancellation, and error plumbing automatically.
/// </summary>
public partial class ProductListViewModel : BaseViewModel
{
    private readonly IProductService   _products;
    private readonly ICartService      _cart;
    private readonly INavigationService _nav;

    [ObservableProperty] private ObservableCollection<Product> _allProducts  = [];
    [ObservableProperty] private ObservableCollection<Product> _filteredProducts = [];
    [ObservableProperty] private ObservableCollection<string>  _categories   = ["All"];
    [ObservableProperty] private string  _selectedCategory = "All";
    [ObservableProperty] private string  _searchText       = string.Empty;
    [ObservableProperty] private int     _cartCount;
    [ObservableProperty] private bool    _showOutOfStock   = true;

    public ProductListViewModel(
        IProductService    products,
        ICartService       cart,
        INavigationService nav,
        ILogger<ProductListViewModel> logger,
        IMessageService    messageService,
        IErrorHandler      errorHandler,
        MauiFrameCoreOptions options)
        : base(logger, messageService, errorHandler, options)
    {
        _products = products;
        _cart     = cart;
        _nav      = nav;
        Title     = "Products";

        _cart.CartChanged += (_, _) => CartCount = _cart.Count;
    }

    // ── Lifecycle — called once by BasePage.OnAppearing ───────────────────────

    protected override async Task InitializeAsync(CancellationToken ct)
    {
        var cats = await _products.GetCategoriesAsync(ct);
        Categories = new ObservableCollection<string>(["All", ..cats]);

        var all = await _products.GetAllAsync(ct);
        AllProducts = new ObservableCollection<Product>(all);
        ApplyFilter();
    }

    // ── Called on every re-appearance (e.g. returning from detail) ────────────

    protected override Task RefreshAsync(CancellationToken ct)
    {
        CartCount = _cart.Count;   // refresh badge without a full reload
        return Task.CompletedTask;
    }

    // ── Filtering — runs instantly, no async needed ───────────────────────────

    partial void OnSelectedCategoryChanged(string value) => ApplyFilter();
    partial void OnSearchTextChanged(string value)        => ApplyFilter();
    partial void OnShowOutOfStockChanged(bool value)      => ApplyFilter();

    private void ApplyFilter()
    {
        var results = AllProducts.AsEnumerable();

        if (SelectedCategory != "All")
            results = results.Where(p => p.Category == SelectedCategory);

        if (!string.IsNullOrWhiteSpace(SearchText))
            results = results.Where(p =>
                p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                p.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase));

        if (!ShowOutOfStock)
            results = results.Where(p => p.InStock);

        FilteredProducts = new ObservableCollection<Product>(results);
    }

    // ── Commands ──────────────────────────────────────────────────────────────

    [RelayCommand]
    private Task ViewProduct(Product product) =>
        ExecuteSafelyAsync(ct =>
            _nav.NavigateToAsync(Routes.ProductDetail,
                new Dictionary<string, object> { [Routes.Params.Product] = product }));

    [RelayCommand]
    private Task AddToCart(Product product) =>
        ExecuteSafelyAsync(async ct =>
        {
            if (!product.InStock)
            {
                await MessageService.ShowAlertAsync("Out of Stock",
                    $"{product.Name} is currently unavailable.");
                return;
            }
            _cart.Add(product);
            await MessageService.ShowToastAsync($"{product.Name} added to cart");
        });

    [RelayCommand]
    private Task GoToCart() =>
        ExecuteSafelyAsync(ct => _nav.NavigateToAsync(Routes.Cart));
}
