using BurgerOrderingSystem.Application.DTOs.Products;

namespace BurgerOrderingSystem.Application.Interfaces.Services;

public interface IProductService
{
    Task<ProductResponseDto> CreateAsync(CreateProductDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ProductResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ProductResponseDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ProductResponseDto> UpdateAsync(Guid id, UpdateProductDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
