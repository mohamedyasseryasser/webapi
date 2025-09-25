using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using webapi.models.employees;

namespace webapi.models.sales.purchasing
{
    public class PurchasingOrder
    {
        [Key]
        public int id { get; set; }
        public decimal totalamount {  get; set; }
        [Required]
        public string suppliername {  get; set; }
        [Required]
        [ForeignKey("Supplier")]
        public int? supplier_id {  get; set; }
        [Required]
        public Supplier? Supplier { get; set; }
        public ICollection<purchasingorderitems>? purchasingorderitems { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
    }
}
