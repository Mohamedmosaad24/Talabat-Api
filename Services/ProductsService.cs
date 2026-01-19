using Microsoft.EntityFrameworkCore;
using Talabat.Data;
using Talabat.IServices;
using Talabat.Models;

namespace Talabat.Services
{
    public class ProductsService : IProductsService
    {
        private readonly ApplicationDbContext _context;
        public ProductsService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Product> AddProduct(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return product;
        }
        public Product DeleteProduct(Product product) 
        {
            _context.Remove(product);
            _context.SaveChanges(); 
            return product;
        }
        public async Task<IEnumerable<Product>> GetAllProducts()
        {
            var products = await _context.Products.ToListAsync();
            return products;
        }
        public async Task<Product> GetProductById(int id)
        {
            var product = await _context.Products.SingleOrDefaultAsync(g => g.Id == id);
            return product;
        }
        public Product UpdateProduct(Product product) 
        {
            _context.Update(product);
            _context.SaveChanges(); 
            return product;
        }
    }
   }
