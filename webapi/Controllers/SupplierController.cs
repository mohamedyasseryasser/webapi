using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using webapi.DTO.purchasingdto;
using webapi.models.sales;
using webapi.models.sales.purchasing;
using webapi.reprosity;
using webapi.reprosity.purchasing;

namespace webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierController : ControllerBase
    {
        public Iproductreprosity Iproductreprosity { get; }
        public IPurchasingRepository _supplierRepo { get; }

        public SupplierController(Iproductreprosity iproductreprosity,IPurchasingRepository supplierRepo)
        {
            Iproductreprosity = iproductreprosity;
            _supplierRepo = supplierRepo;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var suppliers = await _supplierRepo.GetAllAsync();
            return Ok(suppliers);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var supplier = await _supplierRepo.GetByIdAsync(id);
            if (supplier == null)
                return NotFound();
            var dto = new supplierresponse { 
             id=supplier.Id,
             Name=supplier.Name,
             Phone=supplier.Phone,
            };
            return Ok(dto);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody]SupplierDto supplier)
        {
            if (ModelState.IsValid == true)
            {
                var newsupplier=await _supplierRepo.AddAsync(supplier);
                await _supplierRepo.SaveChangesAsync();
                return CreatedAtAction(nameof(GetById)
                    ,new {ID=newsupplier.Id}
                    ,new supplierresponse { id=newsupplier.Id,Name=newsupplier.Name,Phone=newsupplier.Phone});
            }
          return BadRequest(ModelState);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SupplierDto supplier)
        {
          var exitsupplier = await _supplierRepo.GetByIdAsync(id);
            if (exitsupplier==null)
            {
                return BadRequest("supplier is not found");
            }
            await _supplierRepo.UpdateAsync(supplier,id);
            await _supplierRepo.SaveChangesAsync();
            return Ok(supplier);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _supplierRepo.DeleteAsync(id);
            await _supplierRepo.SaveChangesAsync();
            return NoContent();
        }
        [HttpGet("getsupplierordetails")]
        public async Task<IActionResult> getsupplierorders(int id)
        {
            var result = await _supplierRepo.getsupplierdetails(id);
            if (result==null)
            {
                return BadRequest("supplier is not found");
            }
            var orderdto=new List<ordersdto>();
            foreach (var item in result.purchasingOrders)
            {
                orderdto.Add(new ordersdto
                {
                    Date = item.Date,
                    orderid=item.id,
                    totalamount=item.totalamount,
                });
            }
            var dto = new supplierdetailsdto
            {
                supplierid = result.Id,
                 ordersdtos = orderdto
            };
            return Ok(dto);
        }
        [HttpGet("invoiceorder")]
        public async Task<IActionResult> getinvoiceorder(int orderid)
        {

            var invoice = await _supplierRepo.getorderinvoice(orderid);

            if (invoice == null)
                return NotFound("Invoice not found");

            var dto = new SupplierInvoiceDto
            {
                Id = invoice.Id,
                SupplierId = invoice.Id,
                TotalAmount = invoice.TotalAmount,
                InvoiceDate = invoice.InvoiceDate,
                IsPaid = invoice.IsPaid
            };

            return Ok(dto);
        }
        [HttpGet("getorderitems")]
        public async Task<IActionResult> getorderitems(int orderid)
        {
            var items =await _supplierRepo.getpurchasingorderitems(orderid);

            if (items == null || !items.Any())
                return NotFound("No items found for this order");

            var dtos = items.Select(i => new orderitemsresponsedto
            {
                ProductId=i.product_id.Value,
                Price=i.priceforcustomer,
                ProductName=i.product_name,
                quantity=i.quantity,
            }).ToList();

            return Ok(dtos);
        }
        [HttpPost("createorder")]
        public async Task<IActionResult> createorder([FromBody]PurchasingOrderInputDto dto)
        {
            if (ModelState.IsValid==true)
            {
                Supplier exitsupplier = await _supplierRepo.GetByIdAsync(dto.SupplierId);
                if (exitsupplier==null)
                {
                    return BadRequest("supplier is not fount please create new supplier");
                }
                foreach (var item in dto.Items)
                {
                    var product = await Iproductreprosity.GetProductByIdAsync(item.ProductId);
                    if (product == null)
                    {
                        return BadRequest($"Product with ID {item.ProductId} not found, please add it to store first.");
                    }
                }
                PurchasingOrder neworder = new PurchasingOrder
                {
                    Date = DateTime.Now,
                    //supplier_id = exitsupplier.Id,
                    Supplier=exitsupplier,
                    suppliername = exitsupplier.Name,
                    purchasingorderitems = dto.Items.Select(i => new purchasingorderitems
                    {
                        product_id = i.ProductId,
                        product_name = i.ProductName,
                        originalprice = i.OriginalPrice,
                        priceforcustomer = i.PriceForCustomer,
                        quantity = i.Quantity
                    }).ToList(),
                    totalamount=dto.Items.Sum(i=>i.OriginalPrice*i.Quantity)
                };
                using var transaction = await _supplierRepo.BeginTransactionAsync();
                try
                {
                    await _supplierRepo.createorder(neworder);
                     await _supplierRepo.SaveChangesAsync();
                    //exitsupplier.purchasingOrders.Add(neworder);
                    //await _supplierRepo.SaveChangesAsync();
                    await addproducttostore(neworder.purchasingorderitems);
                    //await _supplierRepo.SaveChangesAsync();
                    await createinvoice(neworder.id);
                    await _supplierRepo.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return Ok(neworder.id);
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(); // إلغاء العملية بالكامل
                    return StatusCode(500, $"Error occurred: {ex.Message}");
                }
            }
            return BadRequest(ModelState);
        }
        [HttpPost("createinvoice")]
        public async Task<IActionResult> createinvoice(int orderid)
        {
            var order =await  _supplierRepo.GetPurchasingOrderbyid(orderid);
            if (order==null)
            {
                return BadRequest("order is not found");
            }
            var invoice = new SupplierInvoice { 
             orderid=order.id,
             InvoiceDate = DateTime.Now,
             SupplierId=order.supplier_id,
             suppliername=order.suppliername,
             TotalAmount=order.totalamount,
             Payments=new List<SupplierPayment>(),
             IsPaid=false,
            };
            await _supplierRepo.addinvoice(invoice);
            var exitsupplier =await _supplierRepo.GetByIdAsync((int)order.supplier_id);
            if(exitsupplier==null)
            {
                return BadRequest("supplier is not found");
            }
            exitsupplier.Invoices.Add(invoice);
            return Ok(invoice.Id);
        }
        [HttpPost("addproducttostore")]
        public async Task<IActionResult> addproducttostore(IEnumerable<purchasingorderitems> products)
        {
            var productIds = products.Select(i => i.product_id).ToList();
            var exitproducts=await Iproductreprosity.getproductsasync(productIds);
            foreach (var item in products)
            {
                var exitproduct = exitproducts.FirstOrDefault(p=>p.id==item.product_id);
                if (exitproduct!=null)
                {
                    exitproduct.quantitystock += item.quantity;
                    exitproduct.updatedAt = DateTime.Now;
                    exitproduct.price = item.priceforcustomer;
                }
                else
                {
                    return BadRequest("product is not found");
                }
            }
            return Ok();
        }
        [HttpPost("addpayment")]
        public async Task<IActionResult> addpayment(SupplierPaymentDto dto)
        {
            var exitinvoice = await _supplierRepo.GetSupplierInvoice(dto.SupplierInvoiceId);
            if (exitinvoice==null)
            {
                return BadRequest("this invoice is not found");
            }
            var exitsupplier = exitinvoice.Supplier;
            if (exitsupplier == null)
            {
                return BadRequest("supplier is not found");
            }
            var newpayment = new SupplierPayment { 
             Amount=dto.Amount,
             PaymentDate=dto.PaymentDate,
             SupplierInvoiceId=exitinvoice.Id,
             SupplierName=exitsupplier.Name,
             PaymentMethod=dto.PaymentMethod,
            };
            using var transaction = await _supplierRepo.BeginTransactionAsync();
            try
            {
                await _supplierRepo.addpayment(newpayment);
                decimal totalpayments = 0;
                foreach (var item in exitinvoice.Payments)
                {
                    totalpayments += item.Amount;
                }
                if (exitinvoice.TotalAmount<=totalpayments)
                {
                    exitinvoice.IsPaid = true;
                }
                await _supplierRepo.SaveChangesAsync();
                await transaction.CommitAsync();
                return Ok(newpayment.Id);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(); // إلغاء العملية بالكامل
                return StatusCode(500, $"Error occurred: {ex.Message}");
            }
         }
        [HttpGet("getpaymentsinvoice")]
        public async Task<IActionResult> getpayments(int invoiceid)
        {
            var result = await _supplierRepo.getpayments(invoiceid);
            if (result==null)
            {
                return NotFound("invoice is not found");
            }
            var dto = result.Select(i=>new SupplierPaymentDto
            {
                Amount=i.Amount,
                PaymentDate=i.PaymentDate,
                PaymentMethod=i.PaymentMethod,
                SupplierInvoiceId=i.SupplierInvoiceId.Value,
            });
            return Ok(dto);
        }
    }
}
   