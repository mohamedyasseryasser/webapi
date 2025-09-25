using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using webapi.models.employees;

namespace webapi.models.sales
{
    public class salesorder
    {
        [Key]
        public int id { get; set; }
        [ForeignKey("customer")]
        public int? customer_id { get; set; }
        public customers? customer { get; set; }
        [ForeignKey("employee")]
        public int? saler_id { get; set; }
        public string? saler_name { get; set; }
        public Employee? employee { get; set; }
        public DateTime date { get; set; } = DateTime.Now;
        public decimal totalamount { get; set; }
        public ICollection<orderitems>? orderitems { get; set; }
    }
}
