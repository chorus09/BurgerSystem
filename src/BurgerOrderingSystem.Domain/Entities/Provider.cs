using BurgerOrderingSystem.Domain.Enums;

namespace BurgerOrderingSystem.Domain.Entities;

public class Provider : AppUser
{
    public Provider()
    {
        Role = Role.Provider;
    }

    public string CompanyName { get; set; } = string.Empty;
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
