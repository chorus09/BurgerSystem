using BurgerOrderingSystem.Application.DTOs.Orders;
using BurgerOrderingSystem.Application.Interfaces.Services;
using BurgerOrderingSystem.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerOrderingSystem.Api.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController(IOrderService orderService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "User")]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequestDto request, CancellationToken cancellationToken)
    {
        var result = await orderService.CreateAsync(request, cancellationToken);
        return Ok(ApiResponse<OrderResponseDto>.Ok(result, "Order created successfully."));
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Provider,User")]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await orderService.GetOrdersAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<OrderResponseDto>>.Ok(result, "Orders fetched successfully."));
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin,Provider,User")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await orderService.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<OrderResponseDto>.Ok(result, "Order fetched successfully."));
    }

    [HttpPut("{id:guid}/approval")]
    [Authorize(Roles = "Admin,Provider")]
    public async Task<IActionResult> UpdateApproval(Guid id, [FromBody] UpdateApprovalStatusRequestDto request, CancellationToken cancellationToken)
    {
        var result = await orderService.UpdateApprovalAsync(id, request, cancellationToken);
        return Ok(ApiResponse<OrderResponseDto>.Ok(result, "Order approval status updated successfully."));
    }

    [HttpPut("{id:guid}/delivery")]
    [Authorize(Roles = "Admin,Provider")]
    public async Task<IActionResult> UpdateDelivery(Guid id, [FromBody] UpdateDeliveryStatusRequestDto request, CancellationToken cancellationToken)
    {
        var result = await orderService.UpdateDeliveryAsync(id, request, cancellationToken);
        return Ok(ApiResponse<OrderResponseDto>.Ok(result, "Order delivery status updated successfully."));
    }
}
