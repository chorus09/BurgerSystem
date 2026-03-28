using FluentValidation;

namespace BurgerOrderingSystem.Application.Validators.Orders;

public class CreateOrderItemRequestValidator : AbstractValidator<BurgerOrderingSystem.Application.DTOs.Orders.CreateOrderItemRequestDto>
{
    public CreateOrderItemRequestValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.Quantity).GreaterThan(0).LessThanOrEqualTo(100);
    }
}
