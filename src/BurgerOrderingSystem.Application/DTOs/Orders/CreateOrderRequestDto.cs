namespace BurgerOrderingSystem.Application.DTOs.Orders;

public class CreateOrderRequestDto
{
    public List<CreateOrderItemRequestDto> Items { get; set; } = new();
}
