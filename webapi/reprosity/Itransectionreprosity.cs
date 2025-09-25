using webapi.models;

namespace webapi.reprosity
{
    public interface Itransectionreprosity
    {
        Task<List<Transection>> GetTransectionsAsync();
        Task AddTransectionAsync(Transection transection);
        Task AddTransectionAsync(List<Transection> transections);
        void UpdateTransection(Transection transection);
        void Delete(Transection transection);
        Task<IEnumerable<Transection>> GetByProductIdAsync(int id);
        Task SaveChangesAsync();
    }
}
