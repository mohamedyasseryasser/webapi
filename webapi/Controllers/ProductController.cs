using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using webapi.DTO;
using webapi.models;
using webapi.reprosity;
using webapi.reprosity.purchasing;

namespace webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IPurchasingRepository _purchasingRepository;
        private readonly Iproductreprosity _productRepository;

        public ProductController(IPurchasingRepository purchasingRepository, Iproductreprosity productRepository)
        {
            _purchasingRepository = purchasingRepository;
            _productRepository = productRepository;
        }

        // ✅ Get all products
        [HttpGet("allproducts")]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                var products = await _productRepository.GetEmployeesAsync();
                var dto = new List<getproductdto>();
                foreach(var item in products)
                {
                    dto.Add(new getproductdto
                    {
                        description=item.description,
                        cat_name=item.category.name,
                        cat_id=item.category.id,
                        createdAt=item.createdAt,
                        name=item.name,
                        price=item.price,
                        quantitystock=item.quantitystock,
                        size=item.size,
                        updatedAt=item.updatedAt,
                        supplier=item.supplier.Name
                    });
                }
                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Something went wrong: {ex.Message}");
            }
        }

        // ✅ Get product by ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            try
            {
                var product = await _productRepository.GetProductByIdAsync(id);
                if (product == null) return NotFound("Product not found");

                var dto = new getproductdto
                {
                    name = product.name,
                    price = product.price,
                    description = product.description,
                    size = product.size,
                    supplier = product.suppliername,
                    createdAt = product.createdAt,
                    updatedAt = product.updatedAt,
                    cat_id = product.category.id,
                    cat_name = product.category.name,
                    quantitystock = product.quantitystock,
                };
                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        // ✅ Add product
        [HttpPost("addproduct")]
        public async Task<IActionResult> AddProduct([FromBody] productinputdto data)
        {
            try
            {
                var supplier = await _purchasingRepository.GetByIdAsync(data.supplierid);
                if (supplier == null) return BadRequest("Supplier not found");

                if (!ModelState.IsValid) return BadRequest(ModelState);

                var product = new Product
                {
                    name = data.name,
                    price = data.price,
                    description = data.description,
                    size = data.size,
                    suplier_id = supplier.Id,
                    suppliername = supplier.Name,
                    createdAt = data.createdAt,
                    updatedAt = data.updatedAt,
                    cat_id = data.cat_id,
                    quantitystock = data.quantitystock
                };

                await _productRepository.AddProductAsync(product);
                await _productRepository.SaveChangesAsync();

                return CreatedAtAction(nameof(GetProductById), new { id = product.id }, null);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error adding product: {ex.Message}");
            }
        }

        // ✅ Update product
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateProduct([FromBody] productinputdto dto, int id)
        {
            try
            {
                var supplier = await _purchasingRepository.GetByIdAsync(dto.supplierid);
                if (supplier == null) return BadRequest("Supplier not found");

                var product = await _productRepository.GetProductByIdAsync(id);
                if (product == null) return NotFound("Product not found");

                product.name = dto.name;
                product.price = dto.price;
                product.description = dto.description;
                product.size = dto.size;
                product.suplier_id = dto.supplierid;
                product.suppliername = supplier.Name;
                product.createdAt = dto.createdAt;
                product.updatedAt = DateTime.Now;
                product.cat_id = dto.cat_id;
                product.quantitystock = dto.quantitystock;

                await _productRepository.UpdateProductAsync(product);
                await _productRepository.SaveChangesAsync();

                return Ok(product);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating product: {ex.Message}");
            }
        }

        // ✅ Delete product
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> RemoveProduct(int id)
        {
            try
            {
                var product = await _productRepository.GetProductByIdAsync(id);
                if (product == null) return NotFound("Product not found");

                await _productRepository.DeleteProductAsync(product);
                await _productRepository.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error deleting product: {ex.Message}");
            }
        }

        // ✅ Download Template CSV
        [HttpGet("download-templet")]
        public IActionResult DownloadFile()
        {
            var fileHeader = "productName,Description,Price,Size,Supplier,Quantity,CatId";
            var bytes = Encoding.UTF8.GetBytes(fileHeader);
            return File(bytes, "text/csv", "product_template.csv");
        }

        // ✅ Import Products from CSV
        [HttpPost("import")]
        public async Task<IActionResult> Import(IFormFile file)
        {
            if (file == null || file.Length == 0) return BadRequest("Please upload a valid CSV file.");

            try
            {
                using var stream = new StreamReader(file.OpenReadStream());
                await stream.ReadLineAsync(); // skip header

                var products = new List<Product>();
                while (!stream.EndOfStream)
                {
                    var line = await stream.ReadLineAsync();
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var values = line.Split(',');
                    if (values.Length < 7) continue;

                    var product = new Product
                    {
                        name = values[0],
                        description = values[1],
                        price = decimal.Parse(values[2]),
                        size = values[3],
                        suppliername = values[4],
                        quantitystock = int.TryParse(values[5], out var q) ? q : 0,
                        cat_id = int.TryParse(values[6], out var catId) ? catId : null,
                        createdAt = DateTime.Now,
                        updatedAt = DateTime.Now
                    };

                    products.Add(product);
                }

                await _productRepository.AddProductsAsync(products);
                await _productRepository.SaveChangesAsync();

                return Ok(new { message = $"{products.Count} products imported successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error importing products: {ex.Message}");
            }
        }

        // ✅ Export Products to CSV
        [HttpGet("export")]
        public async Task<IActionResult> ExportProducts()
        {
            try
            {
                var products = await _productRepository.GetEmployeesAsync();

                var sb = new StringBuilder();
                sb.AppendLine("ProductName,Description,Price,Size,Supplier,Quantity,CategoryId");

                foreach (var p in products)
                {
                    sb.AppendLine($"{p.name},{p.description},{p.price},{p.size},{p.suppliername},{p.quantitystock},{p.category?.id}");
                }

                var bytes = Encoding.UTF8.GetBytes(sb.ToString());
                return File(bytes, "text/csv", "products_export.csv");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error exporting products: {ex.Message}");
            }
        }
    }
}
