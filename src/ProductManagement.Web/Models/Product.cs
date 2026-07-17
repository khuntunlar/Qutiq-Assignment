using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Web.Models;

public class Product
{
    public Guid Uuid { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 999999999.99)]
    public decimal Price { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }
}
