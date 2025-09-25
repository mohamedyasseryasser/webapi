
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using webapi.DTO.salesdto;
using webapi.models;
using webapi.models.employees;
using webapi.models.sales;
using webapi.reprosity;
using webapi.reprosity.salesrepo;

namespace webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly ISalesOrderRepository _salesOrderRepository;
        private readonly Iproductreprosity _productRepository;

        public SalesController(ISalesOrderRepository salesOrderRepository, Iproductreprosity productRepository)
        {
            _salesOrderRepository = salesOrderRepository;
            _productRepository = productRepository;
        }

        [HttpPost("createorder")]
        public async Task<IActionResult> CreateInitialOrder()
        {
            try
            {
                var order = new salesorder
                {
                    saler_name = "",
                    totalamount = 0,
                    orderitems = new List<orderitems>(),
                    date = DateTime.Now
                };

                await _salesOrderRepository.AddSalesOrder(order);
                await _salesOrderRepository.SaveChangesAsync();

                return Ok(order.id);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error creating order: {ex.Message}");
            }
        }

        [HttpPost("addproduct")]
        public async Task<IActionResult> AddProduct(orderitemdto dto)
        {
            try
            {
                var order = await _salesOrderRepository.GetSalesOrderByIdAsync(dto.orderid);
                if (order == null) return BadRequest("Order not found");

                var product = await _productRepository.GetProductByIdAsync(dto.product_id);
                if (product == null) return BadRequest("Product not found");

                if (product.quantitystock < dto.quantity)
                    return BadRequest("Not enough stock");

                var orderItem = new orderitems
                {
                    quantity = dto.quantity,
                    product_id = dto.product_id,
                    product_name = product.name,
                    price = product.price,
                    order_id = dto.orderid
                };

                order.orderitems.Add(orderItem);
                order.totalamount += product.price * dto.quantity;
                product.quantitystock -= dto.quantity;

                await _salesOrderRepository.AddOrderItemInOrder(orderItem);
                await _salesOrderRepository.SaveChangesAsync();

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error adding product: {ex.Message}");
            }
        }

        [HttpPost("customer")]
        public async Task<IActionResult> CustomerDetails(cutomerdto dto)
        {
            try
            {
                var order = await _salesOrderRepository.GetSalesOrderByIdAsync(dto.orderid);
                if (order == null) return BadRequest("Order not found");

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
                if (employee == null) return NotFound("Employee not found");

                // تجهيز بيانات المرتب والعمولة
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

                order.saler_name = employee.fullname;
                order.saler_id = dto.salerid;
                order.customer_id = customer.id;
                customer.salesorders.Add(order);

                await _salesOrderRepository.SaveChangesAsync();

                return Ok(new
                {
                    Employee = employee.fullname,
                    TotalSales = payroll.totalsale,
                    Commission = payroll.comection,
                    SalaryPure = payroll.salarypure
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error handling customer details: {ex.Message}");
            }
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

        [HttpGet("{id:int}")]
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
    }
}
