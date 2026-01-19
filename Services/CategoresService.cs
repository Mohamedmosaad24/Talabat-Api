using Microsoft.EntityFrameworkCore;
using Talabat.Data;
using Talabat.IServices;
using Talabat.Models;

namespace Talabat.Services
{
    public class CategoresService : ICategoresService
    {
        private readonly ApplicationDbContext _context;
        public CategoresService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllCategories()
        {
            var getAllCategories = await _context.Categories.ToListAsync();
            return (getAllCategories);
        }

        public async Task<Category> GetCategoryById(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            return (category);
        }

        public async Task<Category> AddCategory(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
            return (category);
        }

        public Category UpdateCategory(Category category)
        {
            _context.Categories.Update(category);
            _context.SaveChangesAsync();
            return (category);
        }

        public Category DeleteCategory(Category category)
        {
            _context.Categories.Remove(category);
            _context.SaveChanges();
            return category;
        }
    }
   
}
