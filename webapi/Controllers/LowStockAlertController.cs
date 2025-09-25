using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using webapi.models;
using webapi.reprosity;

namespace webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LowStockAlertController : ControllerBase
    {
        public LowStockAlertController(IEmailSender emailSender, Iproductreprosity iproductreprosity, ilowstockalertreprosity ilowstockalertreprosity)
        {
            _emailSender = emailSender;
            Iproductreprosity = iproductreprosity;
            Ilowstockalertreprosity = ilowstockalertreprosity;
        }

        public IEmailSender _emailSender { get; }
        public Iproductreprosity Iproductreprosity { get; }
        public ilowstockalertreprosity Ilowstockalertreprosity { get; }

        [HttpPost("addtotablealert")]
        public async Task<IActionResult> addtoalerttable()
        {
            var threshold = new LowStockAlert();
            var products =await Iproductreprosity.LowStockProductAsync(threshold.threshold);
            if (products == null)
            {
                return BadRequest("there are not lowstockalert");
            }
            var lowstock = new List<LowStockAlert>();
            foreach (var item in products)
            {
                lowstock.Add(new LowStockAlert { alertsent = true, date = DateTime.Now, product_id = item.id });
            }
            Ilowstockalertreprosity.add(lowstock);
            Ilowstockalertreprosity.savedata();
            var body = "<h3>Low Stock Alert</h3><ul>";
            foreach (var product in lowstock)
            {
                body += $"<li>{product.Product.name} - Current: {product.Product.quantitystock}, Min Required: {product.threshold}</li>";
            }
            body += "</ul>";
            await _emailSender.SendEmailAsync("mohamedyasseryasser7@gmail.com", "low stock alert", body);
            return Ok(lowstock);
        }
    }
        }
   