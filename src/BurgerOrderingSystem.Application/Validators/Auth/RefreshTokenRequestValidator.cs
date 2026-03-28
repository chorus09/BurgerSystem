using FluentValidation;

namespace BurgerOrderingSystem.Application.Validators.Auth;

public class RefreshTokenRequestValidator : AbstractValidator<BurgerOrderingSystem.Application.DTOs.Auth.RefreshTokenRequestDto>
{
    public RefreshTokenRequestValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}
