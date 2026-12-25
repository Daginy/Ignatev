using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IgnatevUI.Areas.Admin.Pages
{
    public class IndexModel(IProductService productService) : PageModel
    {
        public List<Tech> Teches { get; set; }
        public async Task OnGetAsync()
        {
            var data = await productService.GetProductListAsync(null);
            Teches = data.Data;
        }
    }
}
