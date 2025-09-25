
using webapi.models;

namespace webapi.reprosity
{
    public interface Iproductreprosity
    {
        Task<List<Product>> GetEmployeesAsync();               // Get all products
        Task<Product?> GetProductByIdAsync(int id);            // Get product by ID
        Task AddProductAsync(Product product);                 // Add product
        Task AddProductsAsync(List<Product> products);         // Add multiple products
        Task UpdateProductAsync(Product product);              // Update product
        Task DeleteProductAsync(Product product);              // Delete product
        Task<List<Product>> LowStockProductAsync(int threshold); // Get low stock products
        Task SaveChangesAsync();
        // Save DB changes
        Task<IEnumerable<Product>> getproductsasync(List<int?> ids);
    }
}
