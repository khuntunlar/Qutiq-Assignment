using ProductManagement.Web.Models;
using ProductManagement.Web.Repositories;
using ProductManagement.Web.ViewModels;

namespace ProductManagement.Web.Services;

public class ProductService(IProductRepository productRepository) : IProductService
{
    private const int PageSize = 5;
    private static readonly HashSet<string> AllowedSorts = ["newest", "price_asc", "price_desc", "name_asc"];

    public async Task<ProductListViewModel> GetProductsAsync(string? search, string? sort, int page)
    {
        var selectedSort = AllowedSorts.Contains(sort ?? string.Empty) ? sort! : "newest";
        var totalItems = await productRepository.CountAsync(search);
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)PageSize));
        var selectedPage = Math.Clamp(page, 1, totalPages);
        var products = await productRepository.GetPagedAsync(search, selectedSort, selectedPage, PageSize);

        return new ProductListViewModel
        {
            Products = products,
            Search = search,
            Sort = selectedSort,
            Page = selectedPage,
            PageSize = PageSize,
            TotalItems = totalItems
        };
    }

    public Task<Product?> GetProductAsync(Guid uuid)
    {
        return productRepository.GetByUuidAsync(uuid);
    }

    public Task CreateProductAsync(Product product)
    {
        product.Uuid = Guid.NewGuid();
        product.CreatedAt = DateTime.UtcNow;

        return productRepository.CreateAsync(product);
    }

    public Task<bool> UpdateProductAsync(Product product)
    {
        return productRepository.UpdateAsync(product);
    }

    public Task<bool> DeleteProductAsync(Guid uuid)
    {
        return productRepository.DeleteAsync(uuid);
    }
}
