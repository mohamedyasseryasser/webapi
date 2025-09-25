
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using webapi.DTO;
using webapi.Internal;
using webapi.models;
using webapi.reprosity;
using webapi.reprosity.purchasing;

namespace webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransectionController : ControllerBase
    {
        private readonly IPurchasingRepository _purchasingRepository;
        private readonly Itransectionreprosity _transectionRepository;
        private readonly Iproductreprosity _productRepository;
        private readonly UserManager<applicationuser> _userManager;

        public TransectionController(
            IPurchasingRepository purchasingRepository,
            Itransectionreprosity transectionRepository,
            Iproductreprosity productRepository,
            UserManager<applicationuser> userManager)
        {
            _purchasingRepository = purchasingRepository;
            _transectionRepository = transectionRepository;
            _productRepository = productRepository;
            _userManager = userManager;
        }

        [HttpPost("addtransection")]
        public async Task<IActionResult> AddTransectionProduct(TransactionCreateDto dto)
        {
            try
            {
                var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userid))
                    return Unauthorized();

                if (!ModelState.IsValid)
                    return BadRequest("Invalid data");

                var product = await _productRepository.GetProductByIdAsync(dto.productid);
                if (product == null)
                    return BadRequest("Product not found");

                var transection = new Transection
                {
                    type = dto.type,
                    quantity = dto.quantity,
                    product_id = dto.productid,
                    date = DateTime.Now,
                    userid = userid,
                    totalamount = dto.quantity * product.price
                };

                if (dto.type == TransactionType.Sale)
                {
                    if (product.quantitystock >= dto.quantity)
                        product.quantitystock -= dto.quantity;
                    else
                        return BadRequest("Quantity stock is not enough");
                }
                else if (dto.type == TransactionType.Purchase)
                {
                    product.quantitystock += dto.quantity;
                }

                await _transectionRepository.AddTransectionAsync(transection);
                await _transectionRepository.SaveChangesAsync();

                await _productRepository.UpdateProductAsync(product);
                await _productRepository.SaveChangesAsync();

                return Ok("Transaction added successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error while adding transaction: {ex.Message}");
            }
        }

        [HttpGet("getalltransecation")]
        public async Task<IActionResult> GetAllTransection()
        {
            try
            {
                var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userid))
                    return Unauthorized();

                var transections = await _transectionRepository.GetTransectionsAsync();

                var dto = transections.Select(item => new gettransectiondto
                {
                    userid = userid,
                    date = item.date,
                    type = item.type,
                    productid = item.product_id,
                    quantity = item.quantity
                }).ToList();

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error while fetching transactions: {ex.Message}");
            }
        }

        [HttpGet("gettransecationbyproduct")]
        public async Task<IActionResult> GetProductTransections(int id)
        {
            try
            {
                var product = await _productRepository.GetProductByIdAsync(id);
                if (product == null)
                    return BadRequest("Product not found");

                var transections = await _transectionRepository.GetByProductIdAsync(id);
                if (transections == null || !transections.Any())
                    return BadRequest("This product has no transactions");

                var dto = transections.Select(item => new gettransectiondto
                {
                    userid = item.userid,
                    date = item.date,
                    type = item.type,
                    productid = item.product_id,
                    quantity = item.quantity
                }).ToList();

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error while fetching product transactions: {ex.Message}");
            }
        }
    }
}
