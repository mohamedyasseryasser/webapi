using System.ComponentModel.DataAnnotations;

namespace webapi.models.sales.purchasing
{
    public class Supplier
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public ICollection<PurchasingOrder>? purchasingOrders { get; set; } = new List<PurchasingOrder>();
        public ICollection<SupplierInvoice>? Invoices { get; set; }= new List<SupplierInvoice>();
    }

}
