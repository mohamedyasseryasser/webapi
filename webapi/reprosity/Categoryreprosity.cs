using Microsoft.EntityFrameworkCore;
using webapi.models;

namespace webapi.reprosity
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly Context _context;

        public CategoryRepository(Context context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            return await _context.categories.ToListAsync();
        }

        public async Task AddCategoryAsync(Category category)
        {
            await _context.categories.AddAsync(category);
        }

        public async Task AddCategoriesAsync(List<Category> categories)
        {
            await _context.categories.AddRangeAsync(categories);
        }

        public void DeleteCategory(Category category)
        {
            _context.categories.Remove(category);
        }

        public void UpdateCategory(Category category)
        {
            _context.categories.Update(category);
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            // Include Products if relationship exists
            return await _context.categories
                                 .Include(c => c.products)
                                 .FirstOrDefaultAsync(c => c.id == id);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
