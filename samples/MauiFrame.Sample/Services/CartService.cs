using MauiFrame.Sample.Models;

namespace MauiFrame.Sample.Services;

/// <summary>
/// Singleton in-memory cart. Raises CartChanged so any ViewModel
/// can react without tight coupling.
/// </summary>
public sealed class CartService : ICartService
{
    private readonly List<CartItem> _items = [];

    public IReadOnlyList<CartItem> Items => _items;
    public int     Count => _items.Sum(i => i.Quantity);
    public decimal Total => _items.Sum(i => i.Total);

    public event EventHandler? CartChanged;

    public void Add(Product product)
    {
        var existing = _items.FirstOrDefault(i => i.Product.Id == product.Id);
        if (existing is not null)
            existing.Quantity++;
        else
            _items.Add(new CartItem(product));

        CartChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Remove(CartItem item)
    {
        _items.Remove(item);
        CartChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Clear()
    {
        _items.Clear();
        CartChanged?.Invoke(this, EventArgs.Empty);
    }
}
