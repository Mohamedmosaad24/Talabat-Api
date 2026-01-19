using Microsoft.EntityFrameworkCore;
using Talabat.Data;
using Talabat.IServices;
using Talabat.Models;

namespace Talabat.Services
{
    public class OrderitemsService : IOrderitemsService
    {
        private readonly ApplicationDbContext _context;
        public OrderitemsService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<OrderItem>> GetAllOrderItems()
        {
            var orderitems = await _context.OrderItems.ToListAsync();
            return (orderitems);
        }

        public async Task<OrderItem> GetOrderItemById(int id)
        {
            var orderitems = await _context.OrderItems.FindAsync(id);
            return orderitems;
        }

        public async Task<OrderItem> AddOrderItem(OrderItem orderItem)
        {
            await _context.OrderItems.AddAsync(orderItem);
            await _context.SaveChangesAsync();
            return orderItem;
        }

        public async Task UpdateOrderItem(OrderItem orderItem)
        {
            _context.OrderItems.Update(orderItem);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteOrderItem(OrderItem orderItem)
        {
            _context.OrderItems.Remove(orderItem);
            await _context.SaveChangesAsync();
        }

        // Fix for CS0535: Implementing the missing interface method  
        public async Task DeleteOrderItem(int id)
        {
            var orderItem = await _context.OrderItems.FindAsync(id);
            if (orderItem != null)
            {
                _context.OrderItems.Remove(orderItem);
                await _context.SaveChangesAsync();
            }
        }
    }
}  
