using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webapi.models.sales
{
    public class Payment
    {
        [Key]
        public int id { get; set; }
        [ForeignKey("salesorder")]
        public int salesorder_id { get; set; }
        public salesorder salesorder { get; set; } = new salesorder();
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public string Method { get; set; }
    }
}
