using BurgerOrderingSystem.Domain.Enums;

namespace BurgerOrderingSystem.Domain.Entities;

public class Admin : AppUser
{
    public Admin()
    {
        Role = Role.Admin;
    }
}
