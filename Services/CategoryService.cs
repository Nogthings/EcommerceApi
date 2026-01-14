using EcommerceApi.Dtos;
using EcommerceApi.Models;
using EcommerceApi.Repositories;

namespace EcommerceApi.Services;

public class CategoryService : ICategoryService
{
  private readonly ICategoryRepository _categoryRepository;

  public CategoryService(ICategoryRepository categoryRepository)
  {
    _categoryRepository = categoryRepository;
  }

  public async Task<IEnumerable<CategoryDto>> GetAllAsync()
  {
    var categories = await _categoryRepository.GetAllAsync();
    return categories.Select(c => new CategoryDto(c.Id, c.Name));
  }

  public async Task<CategoryDto?> GetByIdAsync(int id)
  {
    var category = await _categoryRepository.GetByIdAsync(id);
    return category == null ? null : new CategoryDto(category.Id, category.Name);
  }

  public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
  {
    var category = new Category { Name = dto.Name };
    await _categoryRepository.AddAsync(category);
    return new CategoryDto(category.Id, category.Name);
  }

  public async Task<bool> UpdateAsync(int id, CreateCategoryDto dto)
  {
    var category = await _categoryRepository.GetByIdAsync(id);
    if (category == null) return false;

    category.Name = dto.Name;
    await _categoryRepository.UpdateAsync(category);
    return true;
  }

  public async Task<bool> DeleteAsync(int id)
  {
    var category = await _categoryRepository.GetByIdAsync(id);
    if (category == null) return false;

    await _categoryRepository.DeleteAsync(category);
    return true;
  }
}
