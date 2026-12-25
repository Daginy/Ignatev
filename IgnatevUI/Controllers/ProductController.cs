using Microsoft.AspNetCore.Mvc;

namespace IgnatevUI.Controllers
{
    public class ProductController(IProductService productService,
        ICategoryService categoryService):Controller
    {
       
        public async Task<IActionResult> Index(string? category)
        {
            ViewData["categories"] =(await categoryService.GetCategoryListAsync()).Data;
            var productResponse = await productService.GetProductListAsync(category);
            if (!productResponse.Success)
                return NotFound(productResponse.ErrorMessage);
            return View(productResponse.Data);
        }
    }
}
