using webapi.models;

namespace webapi.reprosity
{
    public interface ilowstockalertreprosity
    {
        public List<LowStockAlert> getall();
        public void add(List<LowStockAlert> lowStock);
        public void savedata();
    }
}
