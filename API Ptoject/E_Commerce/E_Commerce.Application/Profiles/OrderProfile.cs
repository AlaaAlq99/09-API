

using AutoMapper;
using E_Commerce.Application.DTOs.Identity;
using E_Commerce.Application.DTOs.Orders;
using E_Commerce.Domain.Entities.Orders;

namespace E_Commerce.Application.Profiles
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<AddressDTO, OrderAddress>().ReverseMap();
            CreateMap<Order, OrderToReturnDto>()
                   .ForMember(x => x.DeliveryMethod, o => o.MapFrom(x => x.DeliveryMethod.ShortName))
                   .ForMember(x => x.DeliveryMethodCost, o => o.MapFrom(x => x.DeliveryMethod.Cost));


            CreateMap<OrderItem, OrderItemsDto>()
                 .ForMember(x => x.ProductId, o => o.MapFrom(x => x.ItemOrdered.ProductItemId))
                 .ForMember(x => x.ProductName, o => o.MapFrom(x => x.ItemOrdered.ProductName))
                 .ForMember(x => x.PictureUrl, o => o.MapFrom<OrderItemPictureUrlResolver>());


            CreateMap<DeliveryMethod, DeliveryMethodDto>().ReverseMap();
        }

   
    }
}
