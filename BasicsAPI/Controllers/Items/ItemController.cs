using BasicsAPI.Data;
using BasicsAPI.Data.Models;
using BasicsAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BasicsAPI.Controllers.Items
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public ItemController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetItems()
        {
            var items = await _dbContext.Items.ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetItemById(int id)
        {
            var item = await _dbContext.Items.SingleOrDefaultAsync(x => x.Id == id);
            if(item == null)
            {
                return NotFound($"item {id} not found");
            }
            return Ok(item);
        }

        [HttpGet("ItemsWithIdCategory/{idCategory}")]
        public async Task<IActionResult> GetItemsWithIdCategory(int idCategory)
        {
            var item = await _dbContext.Items.Where(x => x.Id == idCategory).ToListAsync();
            if (item == null)
            {
                return NotFound($"item {idCategory} not found");
            }
            return Ok(item);
        }

        [HttpPost] // create item
        public async Task<IActionResult> AddItem([FromForm] mdlItem mdl)
        {
            using var stream = new MemoryStream();
            await mdl.Image.CopyToAsync(stream);

            var item = new Data.Models.Items
            {
                Name = mdl.Name,
                Price = mdl.Price,
                Notes = mdl.Notes,
                CategoryId = mdl.CategoryId,
                Image = stream.ToArray()
            };
            await _dbContext.Items.AddAsync(item);
            await _dbContext.SaveChangesAsync();
            return Ok(item);
        }

        [HttpPut("{id}")] // update item
        public async Task<IActionResult> UpdateItem(int id, [FromForm] mdlItem mdl)
        {
            var item = await _dbContext.Items.SingleOrDefaultAsync(x => x.Id == id);
            if (item == null)
            {
                return NotFound($"item {id} not found");
            }
            if (mdl.Image != null)
            {
                using var stream = new MemoryStream();
                await mdl.Image.CopyToAsync(stream);
                item.Image = stream.ToArray();
            }
            item.Name = mdl.Name;
            item.Price = mdl.Price;
            item.Notes = mdl.Notes;
            item.CategoryId = mdl.CategoryId;
            _dbContext.Items.Update(item);
            await _dbContext.SaveChangesAsync();
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteItem(int id)
        {
            var item = await _dbContext.Items.SingleOrDefaultAsync(x => x.Id == id);
            if (item == null)
            {
                return NotFound($"item {id} not found");
            }
            _dbContext.Items.Remove(item);
            await _dbContext.SaveChangesAsync();
            return Ok($"item {id} deleted successfully");
        }
    }
}
