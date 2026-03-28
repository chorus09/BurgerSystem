using Microsoft.AspNetCore.Http;

namespace BurgerOrderingSystem.Api.Contracts.Products;

public class CreateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; } = true;
    public Guid ProviderId { get; set; }
    public IFormFile Image { get; set; } = null!;
}
