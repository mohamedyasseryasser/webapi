using webapi.models;

namespace webapi.reprosity
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetCategoriesAsync();
        Task<Category?> GetByIdAsync(int id);
        Task AddCategoryAsync(Category category);
        Task AddCategoriesAsync(List<Category> categories);
        void UpdateCategory(Category category);
        void DeleteCategory(Category category);
        Task SaveChangesAsync();
    }
}
