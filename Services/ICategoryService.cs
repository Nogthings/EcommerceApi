using EcommerceApi.Dtos;

namespace EcommerceApi.Services;

public interface ICategoryService
{
  Task<IEnumerable<CategoryDto>> GetAllAsync();
  Task<CategoryDto?> GetByIdAsync(int id);
  Task<CategoryDto> CreateAsync(CreateCategoryDto dto);
  Task<bool> UpdateAsync(int id, CreateCategoryDto dto);
  Task<bool> DeleteAsync(int id);
}
