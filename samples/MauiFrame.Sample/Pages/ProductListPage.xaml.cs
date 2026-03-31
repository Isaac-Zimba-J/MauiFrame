using MauiFrame.Sample.ViewModels;

namespace MauiFrame.Sample.Pages;

public partial class ProductListPage : BasePage<ProductListViewModel>
{
    public ProductListPage(ProductListViewModel vm) : base(vm)
        => InitializeComponent();
}
