using Talabat.Models;

namespace Talabat.IServices
{
    public interface IOrderitemsService
    {
        Task<IEnumerable<OrderItem>> GetAllOrderItems();
        Task<OrderItem> GetOrderItemById(int id);
        Task <OrderItem> AddOrderItem(OrderItem orderItem);
        Task UpdateOrderItem(OrderItem orderItem);
        Task DeleteOrderItem(int id);
    }
}
