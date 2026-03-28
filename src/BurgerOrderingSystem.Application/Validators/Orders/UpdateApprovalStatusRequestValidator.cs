using FluentValidation;

namespace BurgerOrderingSystem.Application.Validators.Orders;

public class UpdateApprovalStatusRequestValidator : AbstractValidator<BurgerOrderingSystem.Application.DTOs.Orders.UpdateApprovalStatusRequestDto>
{
    public UpdateApprovalStatusRequestValidator()
    {
        RuleFor(x => x.ApprovalStatus).IsInEnum();
    }
}
