using MauiFrame.Sample.ViewModels;

namespace MauiFrame.Sample.Pages;

public partial class CartPage : BasePage<CartViewModel>
{
    public CartPage(CartViewModel vm) : base(vm)
        => InitializeComponent();
}
