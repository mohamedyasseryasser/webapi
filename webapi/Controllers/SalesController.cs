
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using webapi.DTO.salesdto;
using webapi.models;
using webapi.models.employees;
using webapi.models.sales;
using webapi.reprosity;
using webapi.reprosity.purchasing;
using webapi.reprosity.salesrepo;

namespace webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly IPurchasingRepository supplierrepo;
        private readonly ISalesOrderRepository _salesOrderRepository;
        private readonly Iproductreprosity _productRepository;

        public SalesController(IPurchasingRepository _supplierrepo,ISalesOrderRepository salesOrderRepository, Iproductreprosity productRepository)
        {
            supplierrepo = _supplierrepo;
            _salesOrderRepository = salesOrderRepository;
            _productRepository = productRepository;
        }
       [HttpGet]
        public async Task<IActionResult> SearchOfCustomers(string phone)
        {
            try
            {
                var customer = await _salesOrderRepository.FindCustomerAsync(phone);
                if (customer == null) return NotFound();

                return Ok(new customerdto { name = customer.name, phone = customer.phone });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error searching customer: {ex.Message}");
            }
        }

        [HttpGet("{id:int}/customerorders")]
        public async Task<IActionResult> CustomerOrders(int id)
        {
            try
            {
                var customer = await _salesOrderRepository.GetCustomerByIdAsync(id);
                if (customer == null) return NotFound();

                var dto = customer.salesorders.Select(o => new orderdto
                {
                    Date = o.date,
                    orderid = o.id,
                    saler_id = o.saler_id
                }).ToList();

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error fetching customer orders: {ex.Message}");
            }
        }

        [HttpGet("{id:int}/orderdetails")]
        public async Task<IActionResult> OrderDetails(int id)
        {
            try
            {
                var order = await _salesOrderRepository.GetSalesOrderByIdAsync(id);
                if (order == null) return NotFound();

                var dto = order.orderitems.Select(i => new salesorderdetailsdto
                {
                    employee = order.saler_name,
                    productid = i.product_id,
                    productname = i.product.name,
                    price = i.product.price,
                    quantity = i.quantity
                }).ToList();

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error fetching order details: {ex.Message}");
            }
        }

        [HttpGet("month-sales")]
        public async Task<IActionResult> MonthSales(int year, int month)
        {
            try
            {
                var result = await _salesOrderRepository.MonthSalesAsync(year, month);
                if (result == null || !result.Any()) return NotFound();

                var dto = new monthsalesdto
                {
                    orderdtos = result.Select(o => new orderdto
                    {
                        Date = o.date,
                        orderid = o.id,
                        saler_id = o.saler_id
                    }).ToList(),
                    totalpay = await _salesOrderRepository.TotalPayMonthAsync(result.ToList()),
                    ordercount = result.Count()
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error fetching month sales: {ex.Message}");
            }
        }

        [HttpGet("year-sales")]
        public async Task<IActionResult> YearSales(int year)
        {
            try
            {
                var result = await _salesOrderRepository.YearSalesAsync(year);
                if (result == null || !result.Any()) return NotFound();

                var dto = new monthsalesdto
                {
                    orderdtos = result.Select(o => new orderdto
                    {
                        Date = o.date,
                        orderid = o.id,
                        saler_id = o.saler_id
                    }).ToList(),
                    totalpay = await _salesOrderRepository.TotalPayMonthAsync(result.ToList()),
                    ordercount = result.Count()
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error fetching year sales: {ex.Message}");
            }
        }
        //------------------------------------------------------------------------------------------------------------
        //------------------------------------------------------------------------------------------------------------
        [HttpPost("createsaleorder")]
        public async Task<IActionResult> CreateSaleOrder([FromBody] saleorderdto dto)
        {
            if (!ModelState.IsValid) return BadRequest();

            using var transaction = await supplierrepo.BeginTransactionAsync();
            try
            {
                var employee = await _salesOrderRepository.GetEmployeeAsync(dto.saler_id);
                if (employee == null)
                {
                    return NotFound("employee is not found");
                }
                var exitorderitems = new List<itemsdata>();
                foreach (var item in dto.items)
                {
                    var product = await _productRepository.GetProductByIdAsync(item.product_id);
                    if (product==null)
                    {
                        return BadRequest($"{item.product_id} is not found");
                    }
                    else
                    {
                        if (product.quantitystock >= item.quantity)
                        {
                            product.quantitystock -= item.quantity;
                            exitorderitems.Add(new itemsdata { quantity = item.quantity, productid = product.id, price = product.price, productname = product.name });
                        }
                        else
                        {
                            return BadRequest("stockquantity is not enogth");
                        }
                    }
                }
                var neworder = new salesorder
                {
                    date = dto.date,
                    saler_id = employee.id,
                    saler_name = employee.fullname,
                    orderitems = exitorderitems.Select(i => new orderitems
                    {
                        product_id = i.productid,
                        price = i.price,
                        quantity = i.quantity,
                        product_name = i.productname,
                    }).ToList(),
                    totalamount = exitorderitems.Sum(i => (i.price*i.quantity)),
                };

                await _salesOrderRepository.AddSalesOrder(neworder);
                await _salesOrderRepository.SaveChangesAsync();
                var customerdto = new cutomerdto
                {
                    name = dto.customerdetails.name,
                    phone = dto.customerdetails.phone,
                    salerid = employee.id,
                    orderid = neworder.id
                };

                // 🔹 هنا بندخل الـ Service Method الجديدة
                await HandleCustomerDetailsAsync(customerdto);

                // SaveChanges مرة واحدة تكفي (لو عايز تتأكد إن كل حاجة محفوظة)
                await _salesOrderRepository.SaveChangesAsync();
              //  await _productRepository.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok(new
                {
                    OrderId = neworder.id,
                    TotalAmount = neworder.totalamount
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, $"Error occurred: {ex.Message}");
            }
        }

        //------------------------------------------------------------------------------------------------------------
        // Service Method (مش HttpPost)
        private async Task HandleCustomerDetailsAsync(cutomerdto dto)
        {
            var order = await _salesOrderRepository.GetSalesOrderByIdAsync(dto.orderid);
            if (order == null) throw new Exception("Order not found");

            var customer = await _salesOrderRepository.FindCustomerAsync(dto.phone);
            if (customer == null)
            {
                customer = new customers
                {
                    totalpay = order.totalamount,
                    phone = dto.phone,
                    name = dto.name,
                    salesorders = new List<salesorder>()
                };
                await _salesOrderRepository.CreateCustomer(customer);
            }
            else
            {
                customer.totalpay += order.totalamount;
                customer.salesorders ??= new List<salesorder>();
            }

            var employee = await _salesOrderRepository.GetEmployeeAsync(dto.salerid);

            int month = DateTime.UtcNow.Month;
            int year = DateTime.UtcNow.Year;
            var payroll = employee.payRolly.FirstOrDefault(p => p.month == month && p.year == year);

            if (payroll == null)
            {
                payroll = new EmployeesPayRolly
                {
                    employeeid = employee.id,
                    FullName = employee.fullname,
                    JobTitle = "saler",
                    BasicSalary = employee.salary,
                    month = month,
                    year = year,
                    totalsale = order.totalamount,
                    comection = order.totalamount * 0.01m, // 1% عمولة
                    salarypure = employee.salary + (order.totalamount * 0.01m),
                    salesorders = new List<salesorder> { order }
                };
                employee.payRolly.Add(payroll);
            }
            else
            {
                payroll.totalsale += order.totalamount;
                payroll.comection += order.totalamount * 0.01m;
                payroll.salarypure = payroll.BasicSalary + payroll.comection + (payroll.bonus ?? 0) - (payroll.discount ?? 0);
                payroll.salesorders ??= new List<salesorder>();
                payroll.salesorders.Add(order);
            }

            customer.salesorders.Add(order);
        }

        
    }

} 
