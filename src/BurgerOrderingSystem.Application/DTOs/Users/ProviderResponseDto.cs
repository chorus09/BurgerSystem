using BurgerOrderingSystem.Domain.Enums;

namespace BurgerOrderingSystem.Application.DTOs.Users;

public class ProviderResponseDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public Role Role { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
