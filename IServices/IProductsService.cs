using Talabat.Models;

namespace Talabat.IServices
{
    public interface IProductsService
    {
        Task<IEnumerable<Product>> GetAllProducts();
        Task<Product> GetProductById(int id);
        Task<Product> AddProduct(Product product);
        Product UpdateProduct(Product product);
        Product DeleteProduct(Product product);

    }
}
