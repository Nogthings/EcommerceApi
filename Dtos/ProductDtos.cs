using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.Dtos
{
    public record ProductDto(
        int Id,
        string Name,
        string Slug,
        string Description,
        decimal Price,
        int Stock,
        string ImageUrl,
        string CategoryName
    );

    public record CreateProductDto(
        [Required] string Name,
        [Required] string Description,
        [Range(1, 100000)] decimal Price,
        [Range(0, int.MaxValue)] int Stock,
        [Required] int CategoryId,
        [Required] string Sku,
        [Required] string ImageUrl
    );
}