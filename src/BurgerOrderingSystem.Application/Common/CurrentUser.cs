using BurgerOrderingSystem.Domain.Enums;

namespace BurgerOrderingSystem.Application.Common;

public class CurrentUser
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public Role Role { get; set; }
    public bool IsAuthenticated { get; set; }
}
