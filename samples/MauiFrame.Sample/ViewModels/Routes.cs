namespace MauiFrame.Sample.ViewModels;

/// <summary>
/// Centralised route constants — eliminates magic strings throughout the app.
/// Every navigation call uses these constants so a rename is a single change.
/// </summary>
public static class Routes
{
    public const string ProductList  = "//products";
    public const string ProductDetail = "detail";
    public const string Cart          = "cart";

    public static class Params
    {
        public const string Product = "product";
    }
}
