using MauiFrame.Sample.Models;

namespace MauiFrame.Sample.Services;

/// <summary>
/// In-memory product catalogue. Replace with a real API client in production.
/// Simulates realistic async latency so the busy/loading UI states are exercised.
/// </summary>
public sealed class ProductService : IProductService
{
    private static readonly IReadOnlyList<Product> _products =
    [
        new(1,  "Mechanical Keyboard",    "Full-size, Cherry MX Blue switches",     129.99m, "Electronics", true),
        new(2,  "Wireless Mouse",         "Ergonomic, 2.4GHz, 90-day battery",       49.99m, "Electronics", true),
        new(3,  "4K Monitor",             "27\" IPS, 144Hz, HDR400",               549.99m, "Electronics", true),
        new(4,  "USB-C Hub",              "7-in-1, 100W PD, 4K HDMI",              39.99m,  "Electronics", false),
        new(5,  "Standing Desk",          "Electric, height adjustable, 140cm",    399.99m, "Furniture",   true),
        new(6,  "Ergonomic Chair",        "Lumbar support, mesh back, 5yr warranty",299.99m,"Furniture",   true),
        new(7,  "Desk Lamp",              "LED, wireless charging base, dimmable",  79.99m, "Furniture",   true),
        new(8,  "Notebook — Dotted",      "A5, 160 pages, lay-flat binding",         12.99m, "Stationery",  true),
        new(9,  "Gel Pen Set",            "12 colours, 0.5mm, archival ink",          8.99m, "Stationery",  true),
        new(10, "Cable Management Kit",   "Velcro wraps, clips, and tray",           14.99m, "Accessories", true),
        new(11, "Monitor Arm",            "Single, full-motion, VESA 75/100",       89.99m, "Accessories", false),
        new(12, "Webcam 4K",              "Auto-focus, built-in ring light",        119.99m, "Electronics", true),
    ];

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default)
    {
        await Task.Delay(600, ct); // simulate network
        return _products;
    }

    public async Task<IReadOnlyList<Product>> GetByCategoryAsync(string category, CancellationToken ct = default)
    {
        await Task.Delay(400, ct);
        return _products.Where(p => p.Category == category).ToList();
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        await Task.Delay(200, ct);
        return _products.FirstOrDefault(p => p.Id == id);
    }

    public async Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken ct = default)
    {
        await Task.Delay(200, ct);
        return _products.Select(p => p.Category).Distinct().Order().ToList();
    }
}
