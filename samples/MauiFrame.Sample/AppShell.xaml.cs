using MauiFrame.Sample.ViewModels;

namespace MauiFrame.Sample;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(Routes.ProductDetail, typeof(Pages.ProductDetailPage));
        Routing.RegisterRoute(Routes.Cart,          typeof(Pages.CartPage));
    }
}
