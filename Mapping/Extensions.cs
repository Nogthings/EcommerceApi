using EcommerceApi.Dtos;
using EcommerceApi.Models;

namespace EcommerceApi.Mapping;

public static class Extensions
{
    public static ProductDto AsDto(this Product product)
    {
        return new ProductDto(
                product.Id,
                product.Name,
                product.Slug,
                product.Description,
                product.Price,
                product.Stock,
                product.ImageUrl,
                product.Category?.Name ?? "Uncategorized"
            );
    }

}
