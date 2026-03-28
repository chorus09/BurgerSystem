using FluentValidation;

namespace BurgerOrderingSystem.Application.Validators.Users;

public class CreateAdminRequestValidator : AbstractValidator<BurgerOrderingSystem.Application.DTOs.Users.CreateAdminRequestDto>
{
    public CreateAdminRequestValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(255);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).Matches("[A-Z]").Matches("[a-z]").Matches("[0-9]");
    }
}
