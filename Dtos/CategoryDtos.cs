using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.Dtos;

public record CategoryDto(int Id, string Name);

public record CreateCategoryDto(
  [Required, MaxLength(50)] string Name
);
