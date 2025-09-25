using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webapi.models.sales.purchasing
{
    public class SupplierPayment
    {
        [Key]
        public int Id { get; set; }
        public string SupplierName { get; set; }
        [Required]
        [ForeignKey("SupplierInvoice")]
        public int? SupplierInvoiceId { get; set; }
        public SupplierInvoice? SupplierInvoice { get; set; }
        [Required]
        public decimal Amount { get; set; }
        [Required]
        public string PaymentMethod { get; set; }  // Cash, Bank Transfer, etc.
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    }

}
