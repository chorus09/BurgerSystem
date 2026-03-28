using AutoMapper;
using BurgerOrderingSystem.Application.DTOs.Orders;
using BurgerOrderingSystem.Application.Interfaces;
using BurgerOrderingSystem.Application.Interfaces.Repositories;
using BurgerOrderingSystem.Application.Interfaces.Services;
using BurgerOrderingSystem.Domain.Entities;
using BurgerOrderingSystem.Domain.Enums;
using BurgerOrderingSystem.Shared.Exceptions;

namespace BurgerOrderingSystem.Infrastructure.Services;

public class OrderService(
    IOrderRepository orderRepository,
    IProductRepository productRepository,
    IAppUserRepository userRepository,
    ICurrentUserService currentUserService,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IOrderService
{
    public async Task<OrderResponseDto> CreateAsync(CreateOrderRequestDto request, CancellationToken cancellationToken = default)
    {
        var currentUser = currentUserService.GetCurrentUser();
        if (currentUser.Role != Role.User)
        {
            throw new ForbiddenException("Only users can create orders.");
        }

        var user = await userRepository.GetByIdAsync(currentUser.UserId, cancellationToken) as User
            ?? throw new NotFoundException("User not found.");

        var productIds = request.Items.Select(x => x.ProductId).Distinct().ToList();
        var products = (await productRepository.GetAllWithProviderAsync(cancellationToken))
            .Where(x => productIds.Contains(x.Id))
            .ToList();

        if (products.Count != productIds.Count)
        {
            throw new ValidationAppException("Order creation failed.", ["One or more products do not exist."]);
        }

        if (products.Any(x => !x.IsAvailable))
        {
            throw new ValidationAppException("Order creation failed.", ["Unavailable products cannot be ordered."]);
        }

        var providerIds = products.Select(x => x.ProviderId).Distinct().ToList();
        if (providerIds.Count != 1)
        {
            throw new ValidationAppException("Order creation failed.", ["All order items must belong to the same provider."]);
        }

        var providerId = providerIds.Single();
        var provider = await userRepository.GetByIdAsync(providerId, cancellationToken) as Provider
            ?? throw new NotFoundException("Provider not found.");

        var order = new Order
        {
            UserId = user.Id,
            ProviderId = provider.Id,
            ApprovalStatus = ApprovalStatus.Pending,
            DeliveryStatus = DeliveryStatus.Pending,
            OrderItems = new List<OrderItem>()
        };

        decimal total = 0;
        foreach (var item in request.Items)
        {
            var product = products.Single(x => x.Id == item.ProductId);
            var lineTotal = product.Price * item.Quantity;
            total += lineTotal;

            order.OrderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = item.Quantity,
                UnitPrice = product.Price,
                LineTotal = lineTotal
            });
        }

        order.TotalAmount = total;

        await orderRepository.AddAsync(order, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var savedOrder = await orderRepository.GetDetailedByIdAsync(order.Id, cancellationToken) ?? order;
        return mapper.Map<OrderResponseDto>(savedOrder);
    }

    public async Task<IReadOnlyCollection<OrderResponseDto>> GetOrdersAsync(CancellationToken cancellationToken = default)
    {
        var currentUser = currentUserService.GetCurrentUser();
        IReadOnlyCollection<Order> orders = currentUser.Role switch
        {
            Role.Admin => await orderRepository.GetAllDetailedAsync(cancellationToken),
            Role.Provider => await orderRepository.GetByProviderIdAsync(currentUser.UserId, cancellationToken),
            Role.User => await orderRepository.GetByUserIdAsync(currentUser.UserId, cancellationToken),
            _ => throw new ForbiddenException("Unauthorized access to orders.")
        };

        return mapper.Map<IReadOnlyCollection<OrderResponseDto>>(orders);
    }

    public async Task<OrderResponseDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var currentUser = currentUserService.GetCurrentUser();
        var order = await orderRepository.GetDetailedByIdAsync(id, cancellationToken)
                    ?? throw new NotFoundException("Order not found.");

        EnsureCanAccessOrder(currentUser, order);
        return mapper.Map<OrderResponseDto>(order);
    }

    public async Task<OrderResponseDto> UpdateApprovalAsync(Guid id, UpdateApprovalStatusRequestDto request, CancellationToken cancellationToken = default)
    {
        var currentUser = currentUserService.GetCurrentUser();
        var order = await orderRepository.GetDetailedByIdAsync(id, cancellationToken)
                    ?? throw new NotFoundException("Order not found.");

        EnsureProviderOrAdmin(currentUser, order.ProviderId);
        order.ApprovalStatus = request.ApprovalStatus;

        if (request.ApprovalStatus == ApprovalStatus.Rejected)
        {
            order.DeliveryStatus = DeliveryStatus.Pending;
        }

        orderRepository.Update(order);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<OrderResponseDto>(order);
    }

    public async Task<OrderResponseDto> UpdateDeliveryAsync(Guid id, UpdateDeliveryStatusRequestDto request, CancellationToken cancellationToken = default)
    {
        var currentUser = currentUserService.GetCurrentUser();
        var order = await orderRepository.GetDetailedByIdAsync(id, cancellationToken)
                    ?? throw new NotFoundException("Order not found.");

        EnsureProviderOrAdmin(currentUser, order.ProviderId);
        if (order.ApprovalStatus != ApprovalStatus.Approved && request.DeliveryStatus == DeliveryStatus.Delivered)
        {
            throw new ValidationAppException("Delivery update failed.", ["Only approved orders can be marked as delivered."]);
        }

        order.DeliveryStatus = request.DeliveryStatus;
        orderRepository.Update(order);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<OrderResponseDto>(order);
    }

    private static void EnsureCanAccessOrder(BurgerOrderingSystem.Application.Common.CurrentUser currentUser, Order order)
    {
        if (currentUser.Role == Role.Admin) return;
        if (currentUser.Role == Role.User && currentUser.UserId == order.UserId) return;
        if (currentUser.Role == Role.Provider && currentUser.UserId == order.ProviderId) return;
        throw new ForbiddenException("You are not allowed to access this order.");
    }

    private static void EnsureProviderOrAdmin(BurgerOrderingSystem.Application.Common.CurrentUser currentUser, Guid providerId)
    {
        if (currentUser.Role == Role.Admin) return;
        if (currentUser.Role == Role.Provider && currentUser.UserId == providerId) return;
        throw new ForbiddenException("You are not allowed to modify this order.");
    }
}
