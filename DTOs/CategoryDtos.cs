using System.ComponentModel.DataAnnotations;

namespace InventorySystem.DTOs;

public record CategoryDto(int Id, string Name, string? Description, int ProductCount, DateTime CreatedAt, DateTime UpdatedAt);

public record CreateCategoryDto(
    [Required, MaxLength(100)] string Name,
    [MaxLength(500)] string? Description
);

public record UpdateCategoryDto(
    [Required, MaxLength(100)] string Name,
    [MaxLength(500)] string? Description
);
