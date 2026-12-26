using Microsoft.AspNetCore.Identity;
using System.Security.Claims;


namespace IgnatevUI.Data
{
    public static class DbInit
    {
        public static async Task SeedData(WebApplication app)
        {
            // Создание области видимости
            using var scope = app.Services.CreateScope();

            // Получение менеджера пользователей
            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            string email = "admin@example.com";

            // Поиск администратора
            var admin = await userManager.FindByEmailAsync(email);

            if (admin != null)
            {
                var claims = await userManager.GetClaimsAsync(admin);

                if (claims.Any(c => c.Type == ClaimTypes.Role
                                    && c.Value == "admin"))
                {
                    return;
                }

                throw new InvalidOperationException(
                    "Адрес администратора уже занят обычным пользователем.");
            }

            var password = app.Configuration["Admin:Password"]
                ?? throw new InvalidOperationException(
                    "Пароль администратора не указан.");

            // Создание администратора
            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var db = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            await using var transaction =
                await db.Database.BeginTransactionAsync();

            var result = await userManager.CreateAsync(admin, password);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            // Добавление утверждения администратора
            var claim = new Claim(ClaimTypes.Role, "admin");

            var claimResult = await userManager.AddClaimAsync(admin, claim);

            if (!claimResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ", claimResult.Errors.Select(e => e.Description)));
            }

            await transaction.CommitAsync();
        }
    }
}