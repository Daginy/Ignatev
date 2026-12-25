using IgnatevUI.Interfaces;

namespace IgnatevUI.Services
{
    public class MemoryProductService:IProductService
    {
        List<Tech> _tech;
        List<Category> _categories;
        public MemoryProductService(ICategoryService categoryService)
        {
            _categories = categoryService.GetCategoryListAsync()
            .Result
            .Data;
            SetupData();
        }
        private void SetupData()
        {
            _tech = new List<Tech>
{
    new Tech
    {
        Id = 1,
        Name = "Хонор 200",
        Specs = "Хороший телефон",
        Image = "images/Honor_200.jpg",
        Price = 1300.00,
        CategoryId = _categories.Find(c => c.NormalisedName == "Smartphone").Id,
        Category = _categories.Find(c => c.NormalisedName == "Smartphone")

    },
    new Tech
    {
        Id = 2,
        Name = "Блеквью TAB 15",
        Specs = "Плохой планшет",
        Image = "images/BV_TAB_15.jpg",
        Price = 999.99,
        CategoryId = _categories.Find(c => c.NormalisedName == "Tablet").Id,
        Category = _categories.Find(c => c.NormalisedName == "Tablet")
    },
    new Tech
    {
        Id = 3,
        Name = "Lenovo IdeaPad 3",
        Specs = "Ноутбук для работы и учёбы",
        Image = "images/Lenovo_IdeaPad_3.jpg",
        Price = 3256.25,
        CategoryId = _categories.Find(c => c.NormalisedName == "Laptop").Id,
        Category = _categories.Find(c => c.NormalisedName == "Laptop")
    },
    new Tech
    {
        Id = 4,
        Name = "Sony WH-1000XM5",
        Specs = "Беспроводные наушники с шумоподавлением",
        Image = "images/Sony_WH_1000XM5.jpg",
        Price = 299.99,
        CategoryId = _categories.Find(c => c.NormalisedName == "Headphones").Id,
        Category = _categories.Find(c => c.NormalisedName == "Headphones")
    },
    new Tech
    {
        Id = 5,
        Name = "Samsung Odyssey G5",
        Specs = "Игровой монитор с высокой частотой обновления",
        Image = "images/Samsung_Odyssey_G5.jpg",
        Price = 2500.00,
        CategoryId = _categories.Find(c => c.NormalisedName == "Monitor").Id,
        Category = _categories.Find(c => c.NormalisedName == "Monitor")
    }
};
        }

        public Task<ResponseData<Tech>> CreateProductAsync(Tech product, IFormFile? formFile)
        {
            throw new NotImplementedException();
        }

        public Task DeleteProductAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseData<Tech>> GetProductByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseData<List<Tech>>>  GetProductListAsync( string? сategory)
        {
            ResponseData<List<Tech>> result;
            int? categoryId = null;
            if (сategory != null)
                categoryId = _categories.Find(c => c.NormalisedName.Equals(сategory))?.Id;
            
            var data = _tech.Where(d => categoryId == null || d.CategoryId.Equals(categoryId))?.ToList();

            if (data.Count == 0)
            {
                result = ResponseData<List<Tech>>.Error("Нет выбранной категории");
            }
            else
            {
                result = ResponseData<List<Tech>>.OK(data);
            }
            return Task.FromResult(result);
            
        }

        public Task UpdateProductAsync(int id, Tech product, IFormFile? formFile)
        {
            throw new NotImplementedException();
        }

        
        
       
    }
}
