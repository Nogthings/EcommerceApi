using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EcommerceApi.Dtos;
using EcommerceApi.Services;

namespace EcommerceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
  private readonly ICategoryService _categoryService;

  public CategoriesController(ICategoryService categoryService)
  {
    _categoryService = categoryService;
  }

  [HttpGet]
  public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories()
  {
    return Ok(await _categoryService.GetAllAsync());
  }

  [HttpGet("{id}")]
  public async Task<ActionResult<CategoryDto>> GetCategory(int id)
  {
    var category = await _categoryService.GetByIdAsync(id);
    if (category == null) return NotFound("Category not found");
    return Ok(category);
  }

  [HttpPost]
  [Authorize(Roles = "Admin")]
  public async Task<ActionResult<CategoryDto>> CreateCategory(CreateCategoryDto dto)
  {
    var newCategort = await _categoryService.CreateAsync(dto);
    return CreatedAtAction(nameof(GetCategory), new { id = newCategort.Id }, newCategort);
  }

  [HttpPut("{id}")]
  [Authorize(Roles = "Admin")]
  public async Task<IActionResult> UpdateCategory(int id, CreateCategoryDto dto)
  {
    var update = await _categoryService.UpdateAsync(id, dto);
    if(!update) return NotFound();
    return NoContent();
  }

  [HttpDelete("{id}")]
  [Authorize(Roles = "Admin")]
  public async Task<IActionResult> DeleteCategory(int id)
  {
    var delete = await _categoryService.DeleteAsync(id);
    if(!delete) return NotFound();
    return NoContent();
  }
}
