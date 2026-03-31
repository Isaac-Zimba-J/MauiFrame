using MauiFrame.Sample.Models;

namespace MauiFrame.Sample.Services;

public interface ICartService
{
    IReadOnlyList<CartItem> Items     { get; }
    int                     Count     { get; }
    decimal                 Total     { get; }
    void                    Add(Product product);
    void                    Remove(CartItem item);
    void                    Clear();
    event EventHandler?     CartChanged;
}
