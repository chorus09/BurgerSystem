using BurgerOrderingSystem.Domain.Enums;

namespace BurgerOrderingSystem.Application.DTOs.Orders;

public class UpdateDeliveryStatusRequestDto
{
    public DeliveryStatus DeliveryStatus { get; set; }
}
