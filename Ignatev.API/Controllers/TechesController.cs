using Ignatev.API.Data;
using Ignatev.Domain.Models;
using Ignatev.Domain.Entites;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ignatev.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TechesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public TechesController(
            AppDbContext context,
            IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // Получение всех товаров
        // GET: api/Teches
        [HttpGet]
        [HttpGet]
        public async Task<ActionResult<ResponseData<List<Tech>>>> GetTeches(string? category)
        {
            // Получение товаров с фильтрацией по категории
            var data = await _context.Teches
                .Include(t => t.Category)
                .Where(t => string.IsNullOrEmpty(category)
                    || (t.Category != null &&
                        t.Category.NormalisedName == category))
                .ToListAsync();

            // Проверка наличия товаров
            if (data.Count == 0)
            {
                return ResponseData<List<Tech>>
                    .Error("Нет товаров в выбранной категории");
            }

            // Успешный ответ
            return ResponseData<List<Tech>>.OK(data);
        }

        // Получение товара по Id
        // GET: api/Teches/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Tech>> GetTech(int id)
        {
            var tech = await _context.Teches
                .Include(t => t.Category)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tech == null)
            {
                return NotFound();
            }

            return tech;
        }

        // Изменение товара
        // PUT: api/Teches/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTech(int id, Tech tech)
        {
            if (id != tech.Id)
            {
                return BadRequest();
            }

            if (!await _context.Categories.AnyAsync(
                c => c.Id == tech.CategoryId))
            {
                return BadRequest("Категория не найдена.");
            }

            _context.Entry(tech).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TechExists(id))
                {
                    return NotFound();
                }

                throw;
            }

            return NoContent();
        }

        // Добавление товара
        // POST: api/Teches
        [HttpPost]
        public async Task<ActionResult<Tech>> PostTech(Tech tech)
        {
            if (!await _context.Categories.AnyAsync(
                c => c.Id == tech.CategoryId))
            {
                return BadRequest("Категория не найдена.");
            }

            tech.Category = null;

            _context.Teches.Add(tech);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetTech),
                new { id = tech.Id },
                tech);
        }

        // Удаление товара
        // DELETE: api/Teches/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTech(int id)
        {
            var tech = await _context.Teches.FindAsync(id);

            if (tech == null)
            {
                return NotFound();
            }

            _context.Teches.Remove(tech);

            await _context.SaveChangesAsync();

            return NoContent();
        }
        // Сохранение изображения товара
        // POST: api/Teches/5
        [HttpPost("{id}")]
        public async Task<IActionResult> SaveImage(int id, IFormFile image)
        {
            // Поиск товара по Id
            var tech = await _context.Teches.FindAsync(id);

            if (tech == null)
            {
                return NotFound();
            }

            // Проверка размера файла
            if (image == null || image.Length == 0)
            {
                return BadRequest("Файл не выбран");
            }

            if (image.Length > 5 * 1024 * 1024)
            {
                return BadRequest("Размер файла превышает 5 МБ");
            }

            // Получение расширения файла
            var extension = Path.GetExtension(image.FileName)
                .ToLowerInvariant();

            // Проверка разрешённых расширений
            string[] extensions = { ".jpg", ".jpeg", ".png" };

            if (!extensions.Contains(extension))
            {
                return BadRequest("Недопустимый формат изображения");
            }

            // Путь к папке wwwroot/Images
            var imagesPath = Path.Combine(_env.WebRootPath, "Images");

            // Создание папки, если она отсутствует
            Directory.CreateDirectory(imagesPath);

            // Генерация случайного имени
            var randomName = Path.GetRandomFileName();

            // Установка расширения
            var fileName = Path.ChangeExtension(randomName, extension);

            // Полный путь к файлу
            var filePath = Path.Combine(imagesPath, fileName);

            // Сохранение файла
            await using (var stream = new FileStream(
                filePath, FileMode.CreateNew))
            {
                await image.CopyToAsync(stream);
            }

            // Формирование URL изображения
            var host = $"{Request.Scheme}://{Request.Host}";

            var url = $"{host}/Images/{fileName}";

            // Сохранение URL в базе данных
            tech.Image = url;

            await _context.SaveChangesAsync();

            return Ok();
        }
        // Проверка существования товара
        private bool TechExists(int id)
        {
            return _context.Teches.Any(t => t.Id == id);
        }
    }
}