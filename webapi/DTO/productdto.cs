using System.ComponentModel.DataAnnotations;
using webapi.Internal;

namespace webapi.DTO
{
    public class productinputdto
    {
        public string name { get; set; }
        [Required, MinLength(3)]
        public string description { get; set; }
        [Required(ErrorMessage = "please enter this price")]
        public decimal price { get; set; }
        public int quantitystock { get; set; }
        public int supplierid { get; set; }
        [Required]
        public string size { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
        public int cat_id {get;set;}
    }
    public class getproductdto
    {
        public string name { get; set; }
        [Required, MinLength(3)]
        public string description { get; set; }
        [Required(ErrorMessage = "please enter this price")]
        public decimal price { get; set; }
        public int quantitystock { get; set; }
        public string supplier { get; set; }
        [Required]
        public string size { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
        public string cat_name { get; set; }
        public int cat_id { get; set; }
    }
    public class TransactionCreateDto
    {
        public TransactionType type { get; set; }  
        public int productid { get; set; }
        public int quantity { get; set; }
    }
    public class gettransectiondto
    {
        public DateTime date { get; set; }
        public int productid { get; set; }
        public int quantity { get; set; }
        public string userid { get; set; }
        public TransactionType type { get; set; }
    }
    public class categorydto
    {
     
        public string name { get; set; }
        public string description { get; set; }
    }

}
