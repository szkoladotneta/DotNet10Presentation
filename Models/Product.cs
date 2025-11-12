using System.ComponentModel.DataAnnotations;

namespace DotNet10Presentation.Models;

public record Product(
    [Required] string Name,
    [Range(0.01, double.MaxValue)] decimal Price,
    [Required] string Category
);

public record CreateProductRequest(
    [Required][StringLength(100, MinimumLength = 3)] string Name,
    [Range(0.01, 1000000)] decimal Price,
    [Required] string Category
);

public record ProductResponse(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    int? StockCount,
    string Category,
    DateTime CreatedAt
);
