using FluentValidation;

namespace BurgerOrderingSystem.Application.Validators.Products;

public class UpdateProductValidator : AbstractValidator<BurgerOrderingSystem.Application.DTOs.Products.UpdateProductDto>
{
    public UpdateProductValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.Price).GreaterThan(0);
    }
}
