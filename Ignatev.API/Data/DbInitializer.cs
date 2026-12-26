
using Ignatev.Domain.Entites;
using Microsoft.EntityFrameworkCore;

namespace Ignatev.API.Data
{
    public static class DbInitializer
    {
        public static async Task SeedData(WebApplication app)
        {
            // Создание области видимости
            using var scope = app.Services.CreateScope();

            // Получение контекста базы данных
            var context = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            // Применение миграций
            await context.Database.MigrateAsync();

            // Заполнение таблицы категорий
            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
                    new Category
                    {
                        Name = "Смартфоны",
                        NormalisedName = "Smartphone"
                    },
                    new Category
                    {
                        Name = "Ноутбуки",
                        NormalisedName = "Laptop"
                    },
                    new Category
                    {
                        Name = "Планшеты",
                        NormalisedName = "Tablet"
                    },
                    new Category
                    {
                        Name = "Наушники",
                        NormalisedName = "Headphones"
                    },
                    new Category
                    {
                        Name = "Мониторы",
                        NormalisedName = "Monitor"
                    },
                    new Category
                    {
                        Name = "Телевизоры",
                        NormalisedName = "TV"
                    }
                };

                context.Categories.AddRange(categories);

                await context.SaveChangesAsync();
            }

            // Заполнение таблицы товаров
            if (!await context.Teches.AnyAsync())
            {
                // Получение категорий из базы данных
                var categoriesList = await context.Categories.ToListAsync();

                var teches = new List<Tech>
                {
                    new Tech
                    {
                        Name = "Хонор 200",
                        Specs = "Хороший телефон",
                        Price = 1300,
                        Image = "https://localhost:7002/Images/Honor_200.jpg",
                        CategoryId = categoriesList
                            .First(c => c.NormalisedName == "Smartphone").Id
                    },
                    new Tech
                    {
                        Name = "Блеквью TAB 15",
                        Specs = "Плохой планшет",
                        Price = 999.99,
                        Image = "https://localhost:7002/Images/BV_TAB_15.jpg",
                        CategoryId = categoriesList
                            .First(c => c.NormalisedName == "Tablet").Id
                    },
                    new Tech
                    {
                        Name = "Lenovo IdeaPad 3",
                        Specs = "Ноутбук для работы и учёбы",
                        Price = 3256.25,
                        Image = "https://localhost:7002/Images/Lenovo_IdeaPad_3.jpg",
                        CategoryId = categoriesList
                            .First(c => c.NormalisedName == "Laptop").Id
                    },
                    new Tech
                    {
                        Name = "Sony WH-1000XM5",
                        Specs = "Беспроводные наушники с шумоподавлением",
                        Price = 299.99,
                        Image = "https://localhost:7002/Images/Sony_WH_1000XM5.jpg",
                        CategoryId = categoriesList
                            .First(c => c.NormalisedName == "Headphones").Id
                    },
                    new Tech
                    {
                        Name = "Samsung Odyssey G5",
                        Specs = "Игровой монитор с высокой частотой обновления",
                        Price = 2500,
                        Image = "https://localhost:7002/Images/Samsung_Odyssey_G5.jpg",
                        CategoryId = categoriesList
                            .First(c => c.NormalisedName == "Monitor").Id
                    }
                };

                context.Teches.AddRange(teches);

                await context.SaveChangesAsync();
            }
        }
    }
}