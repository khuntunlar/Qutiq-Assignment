using ProductManagement.Web.Models;
using ProductManagement.Web.ViewModels;

namespace ProductManagement.Web.Services;

public interface IProductService
{
    Task<ProductListViewModel> GetProductsAsync(string? search, string? sort, int page);
    Task<Product?> GetProductAsync(Guid uuid);
    Task CreateProductAsync(Product product);
    Task<bool> UpdateProductAsync(Product product);
    Task<bool> DeleteProductAsync(Guid uuid);
}
