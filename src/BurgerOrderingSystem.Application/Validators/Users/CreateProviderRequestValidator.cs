using FluentValidation;

namespace BurgerOrderingSystem.Application.Validators.Users;

public class CreateProviderRequestValidator : AbstractValidator<BurgerOrderingSystem.Application.DTOs.Users.CreateProviderRequestDto>
{
    public CreateProviderRequestValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(255);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).Matches("[A-Z]").Matches("[a-z]").Matches("[0-9]");
        RuleFor(x => x.CompanyName).NotEmpty().MaximumLength(150);
    }
}
