using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webapi.models.sales
{
    public class orderitems
    {
        [Key]
        public int id { get; set; }
        [ForeignKey("product")]
        public int? product_id { get; set; }
        public string product_name { get; set; }
        public decimal price { get; set; }
        public Product? product { get; set; }
        public int quantity { get; set; }
        [ForeignKey("salesorder")]
        public int? order_id { get; set; }
        public salesorder? salesorder { get; set; }
    }
}
