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

public partial class CartViewModel : BaseViewModel
{
    private readonly ICartService      _cart;
    private readonly INavigationService _nav;

    [ObservableProperty] private ObservableCollection<CartItem> _items = [];
    [ObservableProperty] private decimal _total;
    [ObservableProperty] private bool    _isEmpty = true;
    [ObservableProperty] private bool    _orderPlaced;

    public CartViewModel(
        ICartService       cart,
        INavigationService nav,
        ILogger<CartViewModel> logger,
        IMessageService    messageService,
        IErrorHandler      errorHandler,
        MauiFrameCoreOptions options)
        : base(logger, messageService, errorHandler, options)
    {
        _cart = cart;
        _nav  = nav;
        Title = "Cart";
    }

    // Refresh on every appearance — cart changes on the products screen
    protected override Task InitializeAsync(CancellationToken ct) => LoadCart();
    protected override Task RefreshAsync(CancellationToken ct)    => LoadCart();

    private Task LoadCart() =>
        ExecuteSafelyAsync(_ =>
        {
            Items    = new ObservableCollection<CartItem>(_cart.Items);
            Total    = _cart.Total;
            IsEmpty  = !_cart.Items.Any();
            return Task.CompletedTask;
        });

    [RelayCommand]
    private Task RemoveItem(CartItem item) =>
        ExecuteSafelyAsync(async ct =>
        {
            var confirmed = await MessageService.ShowConfirmAsync(
                "Remove Item",
                $"Remove {item.Product.Name} from cart?");

            if (!confirmed) return;
            _cart.Remove(item);
            await LoadCart();
        });

    [RelayCommand]
    private Task ClearCart() =>
        ExecuteSafelyAsync(async ct =>
        {
            if (!_cart.Items.Any()) return;

            var confirmed = await MessageService.ShowConfirmAsync(
                "Clear Cart", "Remove all items from your cart?");

            if (!confirmed) return;
            _cart.Clear();
            await LoadCart();
        });

    [RelayCommand]
    private Task PlaceOrder() =>
        ExecuteSafelyAsync(async ct =>
        {
            if (!_cart.Items.Any())
            {
                await MessageService.ShowAlertAsync("Empty Cart", "Add items before checking out.");
                return;
            }

            // Simulate order submission
            await Task.Delay(1200, ct);
            _cart.Clear();
            OrderPlaced = true;
            await MessageService.ShowToastAsync("Order placed! Thank you.");
        });

    [RelayCommand]
    private Task ContinueShopping() =>
        ExecuteSafelyAsync(ct => _nav.NavigateToRootAsync());
}
