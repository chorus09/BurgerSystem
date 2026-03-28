using BurgerOrderingSystem.Domain.Enums;

namespace BurgerOrderingSystem.Domain.Entities;

public class User : AppUser
{
    public User()
    {
        Role = Role.User;
    }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
