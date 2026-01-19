using Talabat.Models;

namespace Talabat.IServices
{
    public interface ICartsService
    {
        Task<IEnumerable<Cart>> GetAllCarts();
        Task<Cart> GetCartsById(int id);
        Task<Cart> AddCarts(Cart Cart);
        Cart UpdateCarts(Cart Cart);
        Cart DeleteCarts(Cart Cart);
    }
}
 