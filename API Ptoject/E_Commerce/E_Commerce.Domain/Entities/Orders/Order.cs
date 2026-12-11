
using E_Commerce.Domain.Entities.Common;

namespace E_Commerce.Domain.Entities.Orders
{
    public class Order: BaseEntity<Guid>
    {
        public Order(string buyerEmail, OrderAddress shipToAddress, DeliveryMethod deliveryMethod, 
            ICollection<OrderItem> orderItems, decimal subtotal)
        {
            BuyerEmail = buyerEmail;
            ShipToAddress = shipToAddress;
            DeliveryMethod = deliveryMethod;
            OrderItems = orderItems;
            Subtotal = subtotal;
        }
        public Order()
        {
        }
        public string BuyerEmail { get; set; } = default!;
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public OrderAddress ShipToAddress { get; set; } = default!;
        public DeliveryMethod DeliveryMethod { get; set; } = default!;
        public int DeliveryMethodId { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; } = [];
        public decimal Subtotal { get; set; }
        private decimal GetTotal() => Subtotal + (DeliveryMethod?.Cost ?? 0);

    }
}
