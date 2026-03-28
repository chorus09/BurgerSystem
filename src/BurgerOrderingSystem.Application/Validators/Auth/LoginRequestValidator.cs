using FluentValidation;

namespace BurgerOrderingSystem.Application.Validators.Auth;

public class LoginRequestValidator : AbstractValidator<BurgerOrderingSystem.Application.DTOs.Auth.LoginRequestDto>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}
