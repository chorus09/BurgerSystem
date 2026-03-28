using FluentValidation;

namespace BurgerOrderingSystem.Application.Validators.Products;

public class CreateProductValidator : AbstractValidator<BurgerOrderingSystem.Application.DTOs.Products.CreateProductDto>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.Price).GreaterThan(0);
        RuleFor(x => x.ImageUrl).NotEmpty();
        RuleFor(x => x.ProviderId).NotEmpty();
    }
}
