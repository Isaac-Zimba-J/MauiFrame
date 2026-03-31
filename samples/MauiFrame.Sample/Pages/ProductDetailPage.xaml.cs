using MauiFrame.Sample.ViewModels;

namespace MauiFrame.Sample.Pages;

public partial class ProductDetailPage : BasePage<ProductDetailViewModel>
{
    public ProductDetailPage(ProductDetailViewModel vm) : base(vm)
        => InitializeComponent();
}
