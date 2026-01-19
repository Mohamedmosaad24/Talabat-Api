using Microsoft.EntityFrameworkCore;
using Talabat.Data;
using Talabat.IServices;
using Talabat.Models;

namespace Talabat.Services
{
    public class CartsService : ICartsService
    {
        public ApplicationDbContext _context;
        public CartsService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Cart>> GetAllCarts()
        {
            var getAllCarts = await _context.Carts.ToListAsync();
            return (getAllCarts);
        }
        public async Task<Cart> GetCartsById(int id)
        {
            var cart = await _context.Carts.FindAsync(id);
            return (cart);
        }
        public async Task<Cart> AddCarts(Cart cart)
        {
            await _context.Carts.AddAsync(cart);
            return (cart);
        }
        public Cart UpdateCarts(Cart cart) 
        {
            var updatecart =_context.Carts.Update(cart);
            return (cart);
        }
        public Cart DeleteCarts(Cart cart) 
        {
            var deletecart =_context.Carts.Remove(cart);
            return (cart);
        }
    }
}
