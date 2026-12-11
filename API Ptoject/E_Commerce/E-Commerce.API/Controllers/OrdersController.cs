using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    public class OrdersController : APIBaseController
    {
        private readonly IOrderServices _orderServices;
        public OrdersController(IOrderServices orderServices)
        {
            _orderServices = orderServices;
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<OrderToReturnDto>> CreateOrder(OrderDto orderDto)
        {
            return ToActionResult(await _orderServices.CreateOrderAsync(orderDto,GetEmailFromClaimsPrinciple()));
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetAllOrdersforUser()
        {
            return ToActionResult(await _orderServices.GetAllOrdersForUserAsync(GetEmailFromClaimsPrinciple()));
        }

        [Authorize]
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<OrderToReturnDto>> GetOrderforUserbyId(Guid Id)
        {
            return ToActionResult(await _orderServices.GetOrderByIdAndEmailForUserAsync(Id,GetEmailFromClaimsPrinciple()));
        }

        [AllowAnonymous]
        [HttpGet("DeliveryMethod")]
        public async Task<ActionResult<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethod()
        {
            return ToActionResult(await _orderServices.GetDeliveryMetgodAsync());
        }



    }
}
