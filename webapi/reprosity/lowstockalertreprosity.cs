using webapi.models;

namespace webapi.reprosity
{
    public class lowstockalertreprosity:ilowstockalertreprosity
    {
        public lowstockalertreprosity(Context context)
        {
            Context = context;
        }

        public Context Context { get; }
        public List<LowStockAlert> getall()
        {
            var lows = Context.lowStockAlerts.ToList();
            return lows;
        }
        public void add(List<LowStockAlert> lowStock)
        {
            Context.lowStockAlerts.AddRange(lowStock);
        }
        public void savedata()
        {
            Context.SaveChanges();
        }
    }
}
