using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using webapi.DTO;
using webapi.models;
using webapi.reprosity;

namespace webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="admin")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        /// <summary>
        /// Get category details by Id
        /// </summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCategoryAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);

            if (category == null)
                return NotFound($"Category with Id {id} not found.");

            var dto = new categorydto
            {
                description = category.description,
                name = category.name,
            };

            return Ok(dto);
        }

        /// <summary>
        /// Get all categories
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var cats = await _categoryRepository.GetCategoriesAsync();

            var dto = cats.Select(c => new categorydto
            {
                name = c.name,
                description = c.description
            }).ToList();

            return Ok(dto);
        }

        /// <summary>
        /// Update category by Id
        /// </summary>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCategoryAsync([FromBody] categorydto dto, int id)
        {
            var cat = await _categoryRepository.GetByIdAsync(id);

            if (cat == null)
                return NotFound($"Category with Id {id} not found.");

            cat.description = dto.description;
            cat.name = dto.name;

            _categoryRepository.UpdateCategory(cat);
            await _categoryRepository.SaveChangesAsync();

            return Ok(cat);
        }

        /// <summary>
        /// Delete category by Id
        /// </summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCategoryAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);

            if (category == null)
                return NotFound($"Category with Id {id} not found.");

            _categoryRepository.DeleteCategory(category);
            await _categoryRepository.SaveChangesAsync();

            return Ok($"Category with Id {id} deleted successfully.");
        }

        /// <summary>
        /// Add new category
        /// </summary>
        //[Authorize(Roles = "admin")]
        [HttpPost("add")]
        public async Task<IActionResult> AddCategoryAsync([FromBody] categorydto dto)
        {
            var newCategory = new Category
            {
                name = dto.name,
                description = dto.description
            };

            await _categoryRepository.AddCategoryAsync(newCategory);
            await _categoryRepository.SaveChangesAsync();

            return Ok($"Category '{newCategory.name}' added successfully and id is {newCategory.id}");
        }
    }
}
