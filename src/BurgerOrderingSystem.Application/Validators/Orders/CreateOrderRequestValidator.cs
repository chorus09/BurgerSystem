using FluentValidation;

namespace BurgerOrderingSystem.Application.Validators.Orders;

public class CreateOrderRequestValidator : AbstractValidator<BurgerOrderingSystem.Application.DTOs.Orders.CreateOrderRequestDto>
{
    public CreateOrderRequestValidator()
    {
        RuleFor(x => x.Items).NotEmpty();
        RuleForEach(x => x.Items).SetValidator(new CreateOrderItemRequestValidator());
    }
}
