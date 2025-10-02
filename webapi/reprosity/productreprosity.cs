
using Microsoft.EntityFrameworkCore;
using webapi.models;

namespace webapi.reprosity
{
    public class productreprosity : Iproductreprosity
    {
        private readonly Context _context;

        public productreprosity(Context context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetEmployeesAsync()
        {
            return await _context.products.Include(p => p.category).Include(p=>p.supplier).ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _context.products.Include(p => p.category)
                                          .FirstOrDefaultAsync(p => p.id == id);
        }

        public async Task AddProductAsync(Product product)
        {
            await _context.products.AddAsync(product);
        }

        public async Task AddProductsAsync(List<Product> products)
        {
            await _context.products.AddRangeAsync(products);
        }

        public async Task UpdateProductAsync(Product product)
        {
            _context.products.Update(product);
            await Task.CompletedTask; // just to keep async signature
        }

        public async Task DeleteProductAsync(Product product)
        {
            _context.products.Remove(product);
            await Task.CompletedTask;
        }

        public async Task<List<Product>> LowStockProductAsync(int threshold)
        {
            return await _context.products.Where(p => p.quantitystock <= threshold).ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<Product>> getproductsasync(List<int?> ids)
        {
            return await _context.products.Where(p => ids.Contains(p.id)).ToListAsync(); 
        }
    }
}
