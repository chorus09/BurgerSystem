using BurgerOrderingSystem.Domain.Enums;

namespace BurgerOrderingSystem.Application.DTOs.Orders;

public class OrderResponseDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string UserEmail { get; set; } = string.Empty;
    public Guid ProviderId { get; set; }
    public string ProviderName { get; set; } = string.Empty;
    public ApprovalStatus ApprovalStatus { get; set; }
    public DeliveryStatus DeliveryStatus { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public IReadOnlyCollection<OrderItemResponseDto> Items { get; set; } = Array.Empty<OrderItemResponseDto>();
}
