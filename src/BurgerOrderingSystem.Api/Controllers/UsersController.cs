using BurgerOrderingSystem.Application.DTOs.Users;
using BurgerOrderingSystem.Application.Interfaces.Services;
using BurgerOrderingSystem.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerOrderingSystem.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public class UsersController(IUserService userService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequestDto request, CancellationToken cancellationToken)
    {
        var result = await userService.CreateUserAsync(request, cancellationToken);
        return Ok(ApiResponse<UserResponseDto>.Ok(result, "User created successfully."));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await userService.GetUsersAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<UserResponseDto>>.Ok(result, "Users fetched successfully."));
    }
}
