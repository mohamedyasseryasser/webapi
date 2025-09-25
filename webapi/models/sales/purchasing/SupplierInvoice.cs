using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webapi.models.sales.purchasing
{
    public class SupplierInvoice
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [ForeignKey("Supplier")]
        public int? SupplierId { get; set; }
        public Supplier? Supplier { get; set; }
        [Required]
        public string suppliername {  get; set; }
        [Required]
        public decimal TotalAmount { get; set; }
      
        [ForeignKey("PurchasingOrder")]
        public int? orderid { get; set; }
        public PurchasingOrder? PurchasingOrder { get; set; }
        public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;
        public bool IsPaid { get; set; } = false;
        public ICollection<SupplierPayment> Payments { get; set; } = new List<SupplierPayment>();
    }

}
