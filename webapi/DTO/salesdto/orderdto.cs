namespace webapi.DTO.salesdto
{
    public class orderitemdto
    {
        public int orderid { get; set; }
        public int product_id { get; set; }
        public int quantity { get; set; }

    }
    public class monthsalesdto
    {
        public List<orderdto> orderdtos { get; set; } = new List<orderdto>();
        public decimal totalpay { get; set; }
        public int ordercount { get; set; }

    }
    public class cutomerdto
    {
        public int? salerid { get; set; }
        public int orderid { get; set; }
        public string name { get; set; }
        public string phone { get; set; }
    }
    public class orderdto
    {
        public DateTime Date { get; set; }
        public int orderid { get; set; }
        public int? saler_id { get; set; }

    }
    public class customerdto
    {
        public string name { get; set; }
        public string phone { get; set; }
    }
    public class OrderResponseDto
    {
        public int customerid { get; set; }
        public ICollection<orderitemdto> orderitemdtos { get; set; }
    }
    public class salesorderdetailsdto
    {
        public int? productid { get; set; }
        public int quantity { get; set; }
        public string productname { get; set; }
        public string employee { get; set; }
        public decimal price { get; set; }
    }
    public class saleorderdto
    {
        public DateTime date { get; set; } = DateTime.Now;
      
        public int saler_id { get; set; }
        public customerdto customerdetails { get; set; }
        public List<saleorderitemsdto> items { get; set; }
    }
    public class saleorderitemsdto
    {
        public int quantity { get; set; }
        public int product_id { get; set; }
      

    }
    public class itemsdata
    {
        public int productid {  get; set; }
       public decimal price { get; set; }
        public string productname { get; set; }
        public int quantity { get; set; }
    }
}

