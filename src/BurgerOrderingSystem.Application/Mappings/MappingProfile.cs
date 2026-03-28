using AutoMapper;
using BurgerOrderingSystem.Application.DTOs.Auth;
using BurgerOrderingSystem.Application.DTOs.Orders;
using BurgerOrderingSystem.Application.DTOs.Products;
using BurgerOrderingSystem.Application.DTOs.Users;
using BurgerOrderingSystem.Domain.Entities;

namespace BurgerOrderingSystem.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Admin, UserResponseDto>();
        CreateMap<User, UserResponseDto>();
        CreateMap<Provider, ProviderResponseDto>();

        CreateMap<Product, ProductResponseDto>()
            .ForMember(dest => dest.ProviderName,
                opt => opt.MapFrom(src => src.Provider.CompanyName));

        CreateMap<OrderItem, OrderItemResponseDto>();
        CreateMap<Order, OrderResponseDto>()
            .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User.Email))
            .ForMember(dest => dest.ProviderName, opt => opt.MapFrom(src => src.Provider.CompanyName))
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems));

        CreateMap<AppUser, AuthResponseDto>()
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.AccessToken, opt => opt.Ignore())
            .ForMember(dest => dest.RefreshToken, opt => opt.Ignore())
            .ForMember(dest => dest.AccessTokenExpiresAtUtc, opt => opt.Ignore());
    }
}
