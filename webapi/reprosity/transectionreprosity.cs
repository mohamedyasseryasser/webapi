
using Microsoft.EntityFrameworkCore;
using webapi.models;

namespace webapi.reprosity
{
    public class transectionreprosity : Itransectionreprosity
    {
        private readonly Context _context;

        public transectionreprosity(Context context)
        {
            _context = context;
        }

        public async Task<List<Transection>> GetTransectionsAsync()
        {
            return await _context.transections.Include(t => t.product).ToListAsync();
        }

        public async Task AddTransectionAsync(Transection transection)
        {
            await _context.transections.AddAsync(transection);
        }

        public async Task AddTransectionAsync(List<Transection> transections)
        {
            await _context.transections.AddRangeAsync(transections);
        }

        public void Delete(Transection transection)
        {
            _context.transections.Remove(transection);
        }

        public void UpdateTransection(Transection transection)
        {
            _context.transections.Update(transection);
        }

        public async Task<IEnumerable<Transection>> GetByProductIdAsync(int id)
        {
            return await _context.transections
                                 .Where(t => t.product_id == id)
                                 .Include(t => t.product)
                                 .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
