using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using webapi.Internal;
using webapi.models.sales.purchasing;

namespace webapi.models
{
    public class Transection
    {
        [Key]
        public int id { get; set; }
        public DateTime date { get; set; } = DateTime.Now;
        public TransactionType type { get; set; }
        public decimal totalamount { get; set; }
        public int quantity { get; set; }
        [ForeignKey("product")]
        public int product_id { get; set; }
        public Product? product { get; set; }
        [ForeignKey("user")]
        public string userid { get; set; }
        public applicationuser? user { get; set; }
    }
}
