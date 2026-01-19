using Talabat.Models;

namespace Talabat.IServices
{
    public interface ICategoresService
    {
        Task<IEnumerable<Category>> GetAllCategories();
        Task<Category> GetCategoryById(int id);
        Task<Category> AddCategory(Category category);
        Category UpdateCategory(Category category);
        Category DeleteCategory(Category category);

    }
}
