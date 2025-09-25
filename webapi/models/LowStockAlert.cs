using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webapi.models
{
    public class LowStockAlert
    {
        [Key]
        public int id { get; set; }
        [ForeignKey("product")]
        public int? product_id { get; set; }
        public Product? Product { get; set; }
        public int threshold { get; set; } = 2;
       
        public DateTime date { get; set; } = DateTime.Now;
        public bool alertsent { get; set; }
    }
}
