using BurgerOrderingSystem.Application.Common;

namespace BurgerOrderingSystem.Application.Interfaces.Services;

public interface ICurrentUserService
{
    CurrentUser GetCurrentUser();
}
