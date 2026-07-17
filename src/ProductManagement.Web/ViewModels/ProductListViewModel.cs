using ProductManagement.Web.Models;

namespace ProductManagement.Web.ViewModels;

public class ProductListViewModel
{
    public IReadOnlyList<Product> Products { get; set; } = [];
    public string? Search { get; set; }
    public string Sort { get; set; } = "newest";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 5;
    public int TotalItems { get; set; }

    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalItems / (double)PageSize));
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}
