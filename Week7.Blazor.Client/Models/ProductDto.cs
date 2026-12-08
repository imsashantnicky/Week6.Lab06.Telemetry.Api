using System.ComponentModel.DataAnnotations;

namespace Week7.Blazor.Client.Models;

public sealed class ProductDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Product name is required.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "10000000", ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; set; }
}
