using MauiFrame.Sample.Models;

namespace MauiFrame.Sample.Services;

public interface IProductService
{
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Product>> GetByCategoryAsync(string category, CancellationToken ct = default);
    Task<Product?>               GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<string>>  GetCategoriesAsync(CancellationToken ct = default);
}
