using ProductManagement.Web.Models;

namespace ProductManagement.Web.Repositories;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetPagedAsync(string? search, string sort, int page, int pageSize);
    Task<int> CountAsync(string? search);
    Task<Product?> GetByUuidAsync(Guid uuid);
    Task CreateAsync(Product product);
    Task<bool> UpdateAsync(Product product);
    Task<bool> DeleteAsync(Guid uuid);
}
