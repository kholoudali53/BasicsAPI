using BasicsAPI.Data;
using BasicsAPI.Data.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BasicsAPI.Controllers.Categories
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public CategoriesController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _dbContext.Categories.ToListAsync();
            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategories(int id)
        {
            var c = await _dbContext.Categories.FirstOrDefaultAsync(x => x.Id == id);
            if (c == null)
            {
                return NotFound($"Category {id} not found");
            }
            return Ok(c);
        }

        [HttpPost] // add
        public async Task<IActionResult> AddCategory(string category)
        {
            Category c = new() { Name = category };
            await _dbContext.Categories.AddAsync(c);
            _dbContext.SaveChangesAsync();
            return Ok(c);
        }

        [HttpPut] // edit
        public async Task<IActionResult> UpdateCategory(Category category)
        {
            var c = await _dbContext.Categories.FirstOrDefaultAsync(x=>x.Id == category.Id);
            if (c == null)
            {
                return NotFound($"Category {category.Id} not found");
            }
            c.Name = category.Name;
            _dbContext.SaveChanges();
            return Ok(c);
        }

        [HttpPatch("{id}")] // edit
        public async Task<IActionResult> UpdateCategoryPatch([FromBody] JsonPatchDocument<Category> category, [FromRoute] int id)
        {
            var c = await _dbContext.Categories.FirstOrDefaultAsync(x => x.Id == id);
            if (c == null)
            {
                return NotFound($"Category {id} not found");
            }
            category.ApplyTo(c);
            _dbContext.SaveChanges();
            return Ok(c);
        }


        [HttpDelete("{id}")] // delete
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var c = await _dbContext.Categories.FirstOrDefaultAsync(x => x.Id == id);
            if (c == null)
            {
                return NotFound($"Category {id} not found");
            }
             _dbContext.Categories.Remove(c);
             _dbContext.SaveChangesAsync();
            return Ok(c);
        }
    }
}
