using IgnatevUI.Interfaces;

namespace IgnatevUI.Services
{
    public class MemoryCategoryService: ICategoryService
    {
     
        public Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            List<Category> categories = [
                new Category {Id=1, Name = "Смартфоны", NormalisedName="Smartphone" },
                new Category { Id = 2, Name = "Ноутбуки", NormalisedName = "Laptop" },
                new Category { Id = 3, Name = "Планшеты", NormalisedName = "Tablet" },
                new Category { Id = 4, Name = "Наушники", NormalisedName = "Headphones" },
                new Category { Id = 5, Name = "Мониторы", NormalisedName = "Monitor" },
                new Category { Id = 6, Name = "Телевизоры", NormalisedName = "TV" }
                ];

            //var result = new ResponseData<List<Category>>
            //{
            //    Data = categories,
            //    Success = true
            //};
            return Task.FromResult(ResponseData<List<Category>>.OK(categories));
        }
    }
    
}
