namespace webapi.DTO.purchasingdto
{
    public class SupplierDto
    {
        public string Name { get; set; }
        public string Phone { get; set; }
    }
    public class supplierresponse
    {
        public int id {  get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
    }
    public class PurchasingOrderInputDto
    {
        public int SupplierId { get; set; }
        public List<OrderItemInputDto> Items { get; set; } = new();
    }
    public class PurchasingOrderItemDto
    {
        public int Product_id { get; set; }
        public int CategoryId { get; set; } // هنا بحدد الفئة
        public int Quantity { get; set; }
        public decimal OriginalPrice { get; set; }
        public decimal PriceForCustomer { get; set; }
    }

    public class OrderItemInputDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }   // نخزن اسم المنتج كنسخة وقت الشراء
        public decimal OriginalPrice { get; set; }
        public decimal PriceForCustomer { get; set; }
        public int Quantity { get; set; }
    }
    public class orderitemsresponsedto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int quantity { get; set; }
    }
    public class SupplierInvoiceDto
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsPaid { get; set; }
        public DateTime InvoiceDate { get; set; }
    }

    public class SupplierPaymentDto
    {
         public int SupplierInvoiceId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime PaymentDate { get; set; }
    }
    public class supplierdetailsdto
    {
       public int supplierid {  get; set; }
       public List<ordersdto> ordersdtos { get; set; }
    }
    public class ordersdto
    {
        public int orderid {  get; set; }
        public decimal totalamount { get; set; }
        public DateTime Date {  get; set; }
    }
}
