

using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Orders;

namespace E_Commerce.Application.Contracts
{
    public interface IOrderServices
    {

        Task<Result<OrderToReturnDto>> CreateOrderAsync(OrderDto orderDto, string buyerEmail);

        Task<Result<IReadOnlyList<OrderToReturnDto>>> GetAllOrdersForUserAsync(string email);
        Task<Result<OrderToReturnDto>> GetOrderByIdAndEmailForUserAsync(Guid Id,string email);

        Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMetgodAsync();
    }
}
