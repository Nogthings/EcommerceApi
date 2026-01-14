using EcommerceApi.Common;
using EcommerceApi.Dtos;

namespace EcommerceApi.Services;

public interface IProductService
{
    Task<PageResult<ProductDto>> GetAllAsync(PaginationDto paginationDto);
    Task<ProductDto?> GetByIdAsync(int id);
    Task<ProductDto> CreateAsync(CreateProductDto productDto);
    Task<bool> UpdateAsync(int id, CreateProductDto productDto);
    Task<bool> DeleteAsync(int id);
}