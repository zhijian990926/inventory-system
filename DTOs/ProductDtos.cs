using System.ComponentModel.DataAnnotations;

namespace InventorySystem.DTOs;

public record ProductDto(
    int Id,
    string Name,
    string? Description,
    string? SKU,
    decimal Price,
    int Quantity,
    int LowStockThreshold,
    bool IsActive,
    int CategoryId,
    string? CategoryName,
    bool IsLowStock,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record CreateProductDto(
    [Required, MaxLength(200)] string Name,
    [MaxLength(1000)] string? Description,
    [MaxLength(50)] string? SKU,
    [Range(0, double.MaxValue)] decimal Price,
    [Range(0, int.MaxValue)] int Quantity,
    [Range(1, int.MaxValue)] int LowStockThreshold,
    bool IsActive,
    [Required] int CategoryId
);

public record UpdateProductDto(
    [Required, MaxLength(200)] string Name,
    [MaxLength(1000)] string? Description,
    [MaxLength(50)] string? SKU,
    [Range(0, double.MaxValue)] decimal Price,
    [Range(0, int.MaxValue)] int Quantity,
    [Range(1, int.MaxValue)] int LowStockThreshold,
    bool IsActive,
    [Required] int CategoryId
);

public record LowStockProductDto(int Id, string Name, string? SKU, int Quantity, int LowStockThreshold, string? CategoryName);

public record PagedResult<T>(IEnumerable<T> Items, int TotalCount, int Page, int PageSize, int TotalPages);
