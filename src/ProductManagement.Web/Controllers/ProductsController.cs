using Microsoft.AspNetCore.Mvc;
using ProductManagement.Web.Models;
using ProductManagement.Web.Services;

namespace ProductManagement.Web.Controllers;

public class ProductsController(IProductService productService, ILogger<ProductsController> logger) : Controller
{
    public async Task<IActionResult> Index(string? search, string? sort, int page = 1)
    {
        try
        {
            var viewModel = await productService.GetProductsAsync(search, sort, page);
            return View(viewModel);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Could not load products.");
            TempData["Error"] = "Products could not be loaded. Please check the database connection.";
            return View(new ViewModels.ProductListViewModel());
        }
    }

    public IActionResult Create()
    {
        return View(new Product());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product)
    {
        if (!ModelState.IsValid)
        {
            return View(product);
        }

        try
        {
            await productService.CreateProductAsync(product);
            TempData["Success"] = "Product created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Could not create product.");
            ModelState.AddModelError(string.Empty, "Product could not be created. Please try again.");
            return View(product);
        }
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var product = await productService.GetProductAsync(id);

        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, Product product)
    {
        if (id != product.Uuid)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(product);
        }

        try
        {
            var updated = await productService.UpdateProductAsync(product);
            if (!updated)
            {
                return NotFound();
            }

            TempData["Success"] = "Product updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Could not update product {ProductUuid}.", id);
            ModelState.AddModelError(string.Empty, "Product could not be updated. Please try again.");
            return View(product);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var deleted = await productService.DeleteProductAsync(id);

            TempData[deleted ? "Success" : "Error"] = deleted
                ? "Product deleted successfully."
                : "Product was not found.";
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Could not delete product {ProductUuid}.", id);
            TempData["Error"] = "Product could not be deleted. Please try again.";
        }

        return RedirectToAction(nameof(Index));
    }
}
