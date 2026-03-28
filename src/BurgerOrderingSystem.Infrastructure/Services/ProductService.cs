using AutoMapper;
using BurgerOrderingSystem.Application.DTOs.Products;
using BurgerOrderingSystem.Application.Interfaces;
using BurgerOrderingSystem.Application.Interfaces.Repositories;
using BurgerOrderingSystem.Application.Interfaces.Services;
using BurgerOrderingSystem.Domain.Entities;
using BurgerOrderingSystem.Domain.Enums;
using BurgerOrderingSystem.Shared.Exceptions;

namespace BurgerOrderingSystem.Infrastructure.Services;

public class ProductService(
    IProductRepository productRepository,
    IAppUserRepository userRepository,
    ICurrentUserService currentUserService,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IProductService
{
    public async Task<ProductResponseDto> CreateAsync(CreateProductDto request, CancellationToken cancellationToken = default)
    {
        var currentUser = currentUserService.GetCurrentUser();
        EnsureProviderAccess(currentUser, request.ProviderId);

        var provider = await userRepository.GetByIdAsync(request.ProviderId, cancellationToken) as Provider
            ?? throw new NotFoundException("Provider not found.");

        var product = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            ImageUrl = request.ImageUrl,
            IsAvailable = request.IsAvailable,
            ProviderId = provider.Id
        };

        await productRepository.AddAsync(product, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        var loaded = await productRepository.GetByIdWithProviderAsync(product.Id, cancellationToken) ?? product;
        return mapper.Map<ProductResponseDto>(loaded);
    }

    public async Task<IReadOnlyCollection<ProductResponseDto>> GetAllAsync(CancellationToken cancellationToken = default) =>
        mapper.Map<IReadOnlyCollection<ProductResponseDto>>(await productRepository.GetAllWithProviderAsync(cancellationToken));

    public async Task<ProductResponseDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdWithProviderAsync(id, cancellationToken)
                      ?? throw new NotFoundException("Product not found.");
        return mapper.Map<ProductResponseDto>(product);
    }

    public async Task<ProductResponseDto> UpdateAsync(Guid id, UpdateProductDto request, CancellationToken cancellationToken = default)
    {
        var currentUser = currentUserService.GetCurrentUser();
        var product = await productRepository.GetByIdWithProviderAsync(id, cancellationToken)
                      ?? throw new NotFoundException("Product not found.");

        EnsureProviderAccess(currentUser, product.ProviderId);

        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.IsAvailable = request.IsAvailable;
        if (!string.IsNullOrWhiteSpace(request.ImageUrl))
        {
            product.ImageUrl = request.ImageUrl;
        }

        productRepository.Update(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<ProductResponseDto>(product);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var currentUser = currentUserService.GetCurrentUser();
        var product = await productRepository.GetByIdWithProviderAsync(id, cancellationToken)
                      ?? throw new NotFoundException("Product not found.");

        EnsureProviderAccess(currentUser, product.ProviderId);
        productRepository.Remove(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static void EnsureProviderAccess(BurgerOrderingSystem.Application.Common.CurrentUser currentUser, Guid providerId)
    {
        if (currentUser.Role == Role.Admin)
        {
            return;
        }

        if (currentUser.Role != Role.Provider || currentUser.UserId != providerId)
        {
            throw new ForbiddenException("You can manage only your own products.");
        }
    }
}
