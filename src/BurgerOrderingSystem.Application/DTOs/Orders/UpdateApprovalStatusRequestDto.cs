using BurgerOrderingSystem.Domain.Enums;

namespace BurgerOrderingSystem.Application.DTOs.Orders;

public class UpdateApprovalStatusRequestDto
{
    public ApprovalStatus ApprovalStatus { get; set; }
}
