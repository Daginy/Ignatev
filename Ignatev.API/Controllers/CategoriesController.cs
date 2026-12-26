using Ignatev.API.Data;
using Ignatev.Domain.Models;
using Ignatev.Domain.Entites;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ignatev.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Конструктор
        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        // Получение всех категорий
        // GET: api/Categories
        [HttpGet]
        
        public async Task<ActionResult<ResponseData<List<Category>>>> GetCategories()
        {
            var data = await _context.Categories.ToListAsync();

            if (data.Count == 0)
            {
                return ResponseData<List<Category>>
                    .Error("Категории не найдены");
            }

            return ResponseData<List<Category>>.OK(data);
        }

        // Получение категории по Id
        // GET: api/Categories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Category>> GetCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            return category;
        }

        // Изменение категории
        // PUT: api/Categories/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategory(int id, Category category)
        {
            if (id != category.Id)
            {
                return BadRequest();
            }

            _context.Entry(category).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoryExists(id))
                {
                    return NotFound();
                }

                throw;
            }

            return NoContent();
        }

        // Добавление новой категории
        // POST: api/Categories
        [HttpPost]
        public async Task<ActionResult<Category>> PostCategory(Category category)
        {
            _context.Categories.Add(category);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetCategory),
                new { id = category.Id },
                category);
        }

        // Удаление категории
        // DELETE: api/Categories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            // Проверка наличия товаров в категории
            if (await _context.Teches.AnyAsync(t => t.CategoryId == id))
            {
                return Conflict("Категория содержит товары.");
            }

            _context.Categories.Remove(category);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Проверка существования категории
        private bool CategoryExists(int id)
        {
            return _context.Categories.Any(e => e.Id == id);
        }
    }
}