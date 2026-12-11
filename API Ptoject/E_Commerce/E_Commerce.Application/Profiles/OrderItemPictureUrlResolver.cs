

using AutoMapper;
using E_Commerce.Application.DTOs.Orders;
using E_Commerce.Domain.Entities.Orders;
using Microsoft.Extensions.Options;
using static E_Commerce.Application.Profiles.pictureUrlResorver;

namespace E_Commerce.Application.Profiles
{
    public class OrderItemPictureUrlResolver : IValueResolver<OrderItem, OrderItemsDto, string>
    {
        private readonly UrlSetting urlSetting;
     
        public OrderItemPictureUrlResolver(IOptions<UrlSetting> options)
        {
            urlSetting = options.Value;
        }

        public string Resolve(OrderItem source, OrderItemsDto destination, string destMember, ResolutionContext context)
        {
            var baseUrl = urlSetting.BaseUrl.TrimEnd('/');
            var path = source.ItemOrdered.PictureUrl.TrimStart('/');
            return $"{baseUrl}/Files/{path}";
        }
    }
}
