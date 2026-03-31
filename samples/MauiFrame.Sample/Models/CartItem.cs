namespace MauiFrame.Sample.Models;

public sealed class CartItem
{
    public Product Product  { get; }
    public int     Quantity { get; set; }
    public decimal Total    => Product.Price * Quantity;

    public CartItem(Product product, int quantity = 1)
    {
        Product  = product;
        Quantity = quantity;
    }
}
