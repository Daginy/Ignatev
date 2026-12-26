using Ignatev.Domain.Entites;
using IgnatevUI.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace IgnatevUI.Areas.Admin.Pages
{
    public class CreateModel : PageModel
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public CreateModel(
            IProductService productService,
            ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        // Создаваемый товар
        [BindProperty]
        public Tech Tech { get; set; } = new Tech();

        // Загружаемое изображение
        [BindProperty]
        public IFormFile? Image { get; set; }

        // Список категорий
        public SelectList Categories { get; set; } = null!;

        // Загрузка страницы
        public async Task<IActionResult> OnGetAsync()
        {
            await LoadCategoriesAsync();

            return Page();
        }

        // Обработка отправки формы
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();

                return Page();
            }

            var result = await _productService
                .CreateProductAsync(Tech, Image);

            if (!result.Success)
            {
                ModelState.AddModelError(
                    string.Empty,
                    result.ErrorMessage ?? "Ошибка создания товара");

                await LoadCategoriesAsync();

                return Page();
            }

            return RedirectToPage("./Index");
        }

        // Получение категорий из API
        private async Task LoadCategoriesAsync()
        {
            var result = await _categoryService
                .GetCategoryListAsync();

            if (!result.Success)
            {
                ModelState.AddModelError(
                    string.Empty,
                    result.ErrorMessage ?? "Ошибка загрузки категорий");
            }

            Categories = new SelectList(
                result.Data ?? new List<Category>(),
                "Id",
                "Name");
        }
    }
}