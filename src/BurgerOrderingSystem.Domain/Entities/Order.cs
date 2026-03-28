using BurgerOrderingSystem.Domain.Common;
using BurgerOrderingSystem.Domain.Enums;

namespace BurgerOrderingSystem.Domain.Entities;

public class Order : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public Guid ProviderId { get; set; }
    public Provider Provider { get; set; } = null!;

    public ApprovalStatus ApprovalStatus { get; set; } = ApprovalStatus.Pending;
    public DeliveryStatus DeliveryStatus { get; set; } = DeliveryStatus.Pending;
    public decimal TotalAmount { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
