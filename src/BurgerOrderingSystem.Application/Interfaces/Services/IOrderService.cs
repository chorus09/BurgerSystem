using BurgerOrderingSystem.Application.DTOs.Orders;

namespace BurgerOrderingSystem.Application.Interfaces.Services;

public interface IOrderService
{
    Task<OrderResponseDto> CreateAsync(CreateOrderRequestDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<OrderResponseDto>> GetOrdersAsync(CancellationToken cancellationToken = default);
    Task<OrderResponseDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<OrderResponseDto> UpdateApprovalAsync(Guid id, UpdateApprovalStatusRequestDto request, CancellationToken cancellationToken = default);
    Task<OrderResponseDto> UpdateDeliveryAsync(Guid id, UpdateDeliveryStatusRequestDto request, CancellationToken cancellationToken = default);
}
