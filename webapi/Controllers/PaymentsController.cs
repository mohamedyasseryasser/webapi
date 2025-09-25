using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using webapi.DTO.salesdto;
using webapi.models.sales;
using webapi.reprosity.salesrepo;

namespace webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        public PaymentsController(SalesOrderRepository salesOrderRepository) {
            SalesOrderRepository = salesOrderRepository;
        }
        public SalesOrderRepository SalesOrderRepository { get; }
        [HttpPost("addpayment")]
        public async Task<IActionResult> addpayment(PaymentDto dto)
        {
            var order =await SalesOrderRepository.GetSalesOrderByIdAsync(dto.OrderId);
            if (order==null)
            {
                return NotFound();
            }
            var payment = new Payment
            {
               salesorder_id = dto.OrderId,
                Amount = dto.Amount,
                Method = dto.Method,
                PaymentDate = DateTime.Now
            };
           await SalesOrderRepository.AddPayment(payment);
           await SalesOrderRepository.SaveChangesAsync();
            return Ok(payment.id);
        }
        [HttpGet("by-order/{orderId:int}")]
        public async Task<IActionResult> GetPaymentsByOrder(int orderId)
        {
            var payments =await SalesOrderRepository.GetPaymentByOrderIdAsync(orderId);
            if (payments==null)
                return NotFound();


            var dto = new List<PaymentDto>();
            foreach (var item in payments)
            {
                dto.Add(new PaymentDto { Amount=item.Amount,Method=item.Method,OrderId=item.salesorder_id});
            }
            return Ok(dto);
        }
    }
}
