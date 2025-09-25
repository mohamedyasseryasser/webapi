using System.ComponentModel.DataAnnotations;

namespace webapi.models.sales
{
    public class customers
    {
        [Key]
        public int id { get; set; }
        public string name { get; set; }
        public string phone { get; set; }
        public decimal totalpay { get; set; } = 0;
        public ICollection<salesorder>? salesorders { get; set; }
    }
}
