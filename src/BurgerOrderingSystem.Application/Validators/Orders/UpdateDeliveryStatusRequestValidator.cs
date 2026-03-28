using FluentValidation;

namespace BurgerOrderingSystem.Application.Validators.Orders;

public class UpdateDeliveryStatusRequestValidator : AbstractValidator<BurgerOrderingSystem.Application.DTOs.Orders.UpdateDeliveryStatusRequestDto>
{
    public UpdateDeliveryStatusRequestValidator()
    {
        RuleFor(x => x.DeliveryStatus).IsInEnum();
    }
}
