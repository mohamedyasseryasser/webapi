using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webapi.models.sales.purchasing
{
    public class purchasingorderitems
    {
        [Key]
        public int id { get; set; }
        [ForeignKey("product")]
        public int? product_id { get; set; }
        [Required]
        public string product_name { get; set; }
        [Required]
        public decimal priceforcustomer { get; set; }
        [Required]
        public decimal originalprice {  get; set; }
        public Product? product { get; set; }
        public int quantity { get; set; }
        [ForeignKey("PurchasingOrder")]
        public int? order_id { get; set; }
        public PurchasingOrder? PurchasingOrder { get; set; }
    }
}
