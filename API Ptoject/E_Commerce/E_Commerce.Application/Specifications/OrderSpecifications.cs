


using E_Commerce.Domain.Entities.Orders;

namespace E_Commerce.Application.Specifications
{
    internal class OrderSpecifications : BaseSpecifications<Order, Guid>
    {
        public OrderSpecifications(string email)
        {
            AddCondition(x => x.BuyerEmail == email);
            AddInclude(x => x.DeliveryMethod);
            AddInclude(x => x.OrderItems);

            AddorderByDescending(x => x.OrderDate);
        }
        public OrderSpecifications(Guid Id,string email)
        {
            AddCondition(x => x.BuyerEmail == email && x.Id == Id);
            AddInclude(x => x.DeliveryMethod);
            AddInclude(x => x.OrderItems);


        }
    }
}
