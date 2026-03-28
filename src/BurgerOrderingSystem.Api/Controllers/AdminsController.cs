using BurgerOrderingSystem.Application.DTOs.Users;
using BurgerOrderingSystem.Application.Interfaces.Services;
using BurgerOrderingSystem.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerOrderingSystem.Api.Controllers;

[ApiController]
[Route("api/admins")]
[Authorize(Roles = "Admin")]
public class AdminsController(IAdminService adminService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAdminRequestDto request, CancellationToken cancellationToken)
    {
        var result = await adminService.CreateAdminAsync(request, cancellationToken);
        return Ok(ApiResponse<UserResponseDto>.Ok(result, "Admin created successfully."));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await adminService.GetAdminsAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<UserResponseDto>>.Ok(result, "Admins fetched successfully."));
    }
}
