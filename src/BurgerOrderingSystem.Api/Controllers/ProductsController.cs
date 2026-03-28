using BurgerOrderingSystem.Api.Contracts.Products;
using BurgerOrderingSystem.Application.DTOs.Products;
using BurgerOrderingSystem.Application.Interfaces.Services;
using BurgerOrderingSystem.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerOrderingSystem.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController(IProductService productService, ICloudinaryService cloudinaryService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Admin,Provider")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create([FromForm] CreateProductRequest request, CancellationToken cancellationToken)
    {
        await using var stream = request.Image.OpenReadStream();
        var imageUrl = await cloudinaryService.UploadImageAsync(stream, request.Image.FileName, cancellationToken);

        var dto = new CreateProductDto
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            IsAvailable = request.IsAvailable,
            ProviderId = request.ProviderId,
            ImageUrl = imageUrl
        };

        var result = await productService.CreateAsync(dto, cancellationToken);
        return Ok(ApiResponse<ProductResponseDto>.Ok(result, "Product created successfully."));
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await productService.GetAllAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<ProductResponseDto>>.Ok(result, "Products fetched successfully."));
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await productService.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<ProductResponseDto>.Ok(result, "Product fetched successfully."));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Provider")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Update(Guid id, [FromForm] UpdateProductRequest request, CancellationToken cancellationToken)
    {
        string? imageUrl = null;
        if (request.Image is not null)
        {
            await using var stream = request.Image.OpenReadStream();
            imageUrl = await cloudinaryService.UploadImageAsync(stream, request.Image.FileName, cancellationToken);
        }

        var dto = new UpdateProductDto
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            IsAvailable = request.IsAvailable,
            ImageUrl = imageUrl
        };

        var result = await productService.UpdateAsync(id, dto, cancellationToken);
        return Ok(ApiResponse<ProductResponseDto>.Ok(result, "Product updated successfully."));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin,Provider")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await productService.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponse.Ok("Product deleted successfully."));
    }
}
