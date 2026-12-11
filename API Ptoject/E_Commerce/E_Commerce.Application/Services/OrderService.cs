

using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Orders;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.Orders;

namespace E_Commerce.Application.Services
{
    public class OrderService : IOrderServices
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;

        private readonly IMapper _mapper;

        public OrderService(IBasketRepository basketRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<OrderToReturnDto>> CreateOrderAsync(OrderDto orderDto, string buyerEmail)
        {
            //get basket from basket repo
            var basket =await _basketRepository.GetBasketAsync(orderDto.BasketId);
            if (basket == null) return Result<OrderToReturnDto>.Fail(Error.NotFound("Basket not found", $"Basket with ID {orderDto.BasketId} not found"));
            if(basket.Items.Count == 0) return Result<OrderToReturnDto>.Fail(Error.Validation("Basket is empty", "Cannot create order from an empty basket"));

            var orderItems = new List<OrderItem>(basket.Items.Count);
            var productIds = basket.Items.Select(i => i.Id).ToHashSet();
            var products = (await _unitOfWork.GetRepository<Product, int>().GetAllAsync(new ProductWithIdSpecifications(productIds))).ToDictionary(p => p.Id);
            // ... rest of the implementation
            foreach (var item in basket.Items)
            {
                if(!products.TryGetValue(item.Id ,out var product))
                {
                    return Result<OrderToReturnDto>.Fail(Error.NotFound("Product not found", $"Product with ID {item.Id} not found"));
                }

                orderItems.Add(new OrderItem()
                {
                    Price = product.Price,
                    Quantity = item.Quntity,
                    ItemOrdered = new ProductItemOrdered()
                    {
                        PictureUrl = product.PictureUrl,
                        ProductItemId = product.Id,
                        ProductName = product.Name
                    }

                });

            }

            var orderAddress = _mapper.Map<OrderAddress>(orderDto.ShipToAddress);

            var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod, int>()
                                        .GetByIdAsync(orderDto.DeliveryMethodId);


            
            if (deliveryMethod == null)
            {
                return Result<OrderToReturnDto>.Fail(Error.NotFound("DeliveryMethod not found", $"DeliveryMethod with ID {orderDto.DeliveryMethodId} not found"));
            }



            var subTotal = orderItems.Sum(x => x.Price * x.Quantity);

            var order = new Order(buyerEmail, orderAddress, deliveryMethod, orderItems, subTotal);
            _unitOfWork.GetRepository<Order,Guid>().Add(order);

            var result =await _unitOfWork.SaveChangeAsync();
            if(result == 0)
            {
                return Result<OrderToReturnDto>.Fail(Error.NotFound("order not saved", $"can not create order"));
            }

            await _basketRepository.DeleteBasketAsync(orderDto.BasketId);


            return Result<OrderToReturnDto>.ok(_mapper.Map<OrderToReturnDto>(order));
        }

        public async Task<Result<IReadOnlyList<OrderToReturnDto>>> GetAllOrdersForUserAsync(string email)
        {
            var orders = await _unitOfWork.GetRepository<Order, Guid>().GetAllAsync(new OrderSpecifications(email));
            if (!orders.Any())
            {
                return Result<IReadOnlyList<OrderToReturnDto>>.Fail(Error.NotFound("orders not found", $"no order for this user with email {email}"));
            }
            return Result<IReadOnlyList<OrderToReturnDto>>.ok(_mapper.Map<IReadOnlyList<OrderToReturnDto>>(orders));
        }

        public async Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMetgodAsync()
        {
            var methods = await _unitOfWork.GetRepository<DeliveryMethod, int>().GetAllAsync();
            if(methods.Any())
            {
                return Result<IReadOnlyList<DeliveryMethodDto>>.ok(_mapper.Map<IReadOnlyList<DeliveryMethodDto>>(methods));
            }
            return Result<IReadOnlyList<DeliveryMethodDto>>.Fail(Error.NotFound("method not found", $"no order for this user with email {methods}"));
        }

        public async Task<Result<OrderToReturnDto>> GetOrderByIdAndEmailForUserAsync(Guid Id, string email)
        {
            var order = await _unitOfWork.GetRepository<Order, Guid>().GetByIdAsync(new OrderSpecifications(Id,email));
            if (order is null)
            {
                return Result<OrderToReturnDto>.Fail(Error.NotFound("order not found", $"no order for this user with email {email}"));
            }
            return Result<OrderToReturnDto>.ok(_mapper.Map<OrderToReturnDto>(order));
        }
    }
}


