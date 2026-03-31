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
/// Receives a Product via Shell query parameter, displays details,
/// and allows adding to cart or going back.
/// 
/// Demonstrates:
///   • IQueryAttributable for Shell navigation parameters
///   • ExecuteSafelyAsync for commands
///   • MessageService for user feedback
/// </summary>
[QueryProperty(nameof(ProductParam), Routes.Params.Product)]
public partial class ProductDetailViewModel : BaseViewModel, IQueryAttributable
{
    private readonly ICartService      _cart;
    private readonly INavigationService _nav;

    [ObservableProperty] private Product? _product;
    [ObservableProperty] private int      _quantity = 1;
    [ObservableProperty] private bool     _addedToCart;

    public decimal LineTotal => (Product?.Price ?? 0) * Quantity;

    // Shell sets this property via [QueryProperty]
    public object? ProductParam { get; set; }

    public ProductDetailViewModel(
        ICartService       cart,
        INavigationService nav,
        ILogger<ProductDetailViewModel> logger,
        IMessageService    messageService,
        IErrorHandler      errorHandler,
        MauiFrameCoreOptions options)
        : base(logger, messageService, errorHandler, options)
    {
        _cart = cart;
        _nav  = nav;
        Title = "Product Detail";
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue(Routes.Params.Product, out var val) && val is Product product)
        {
            Product = product;
            Title   = product.Name;
        }
    }

    partial void OnQuantityChanged(int value)
        => OnPropertyChanged(nameof(LineTotal));

    [RelayCommand]
    private Task AddToCart() =>
        ExecuteSafelyAsync(async ct =>
        {
            if (Product is null) return;

            for (var i = 0; i < Quantity; i++)
                _cart.Add(Product);

            AddedToCart = true;
            await MessageService.ShowToastAsync(
                $"{Quantity}× {Product.Name} added to cart");
        });

    [RelayCommand]
    private Task GoBack() =>
        ExecuteSafelyAsync(ct => _nav.NavigateBackAsync());

    [RelayCommand]
    private void IncreaseQuantity()
    {
        if (Quantity < 99) Quantity++;
    }

    [RelayCommand]
    private void DecreaseQuantity()
    {
        if (Quantity > 1) Quantity--;
    }
}
