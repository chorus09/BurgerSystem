using BurgerOrderingSystem.Application.DTOs.Users;
using BurgerOrderingSystem.Application.Interfaces.Services;
using BurgerOrderingSystem.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerOrderingSystem.Api.Controllers;

[ApiController]
[Route("api/providers")]
[Authorize(Roles = "Admin")]
public class ProvidersController(IProviderService providerService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProviderRequestDto request, CancellationToken cancellationToken)
    {
        var result = await providerService.CreateProviderAsync(request, cancellationToken);
        return Ok(ApiResponse<ProviderResponseDto>.Ok(result, "Provider created successfully."));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await providerService.GetProvidersAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<ProviderResponseDto>>.Ok(result, "Providers fetched successfully."));
    }
}
