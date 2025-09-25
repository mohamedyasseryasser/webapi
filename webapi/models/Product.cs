using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using webapi.models.sales.purchasing;

namespace webapi.models
{
    public class Product
    {
        [Key]
        public int id { get; set; }
        [Required]
        public string name { get; set; }
        [Required,MinLength(3)]
        public string description { get; set; }
        [Required(ErrorMessage ="please enter this price")]
        public decimal price { get; set; }
        public int quantitystock { get; set; }
        [ForeignKey("supplier")]
        public int? suplier_id { get; set; }
        public string suppliername { get; set; }
        public Supplier? supplier { get; set; }
        [Required]
        public string size { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
        [ForeignKey("category")]
        public int? cat_id { get; set; }
        public Category? category { get; set; }
        
    }
}
