using IgnatevUI.Data;
using IgnatevUI.Interfaces;
using IgnatevUI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.UI.Services;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Подключение базы данных SQLite
var connectionString =
    builder.Configuration.GetConnectionString("SqLiteConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'SqLiteConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Настройка Identity и простых паролей
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;

    if (builder.Environment.IsDevelopment())
    {
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 6;
        options.Password.RequiredUniqueChars = 1;
    }
})
.AddEntityFrameworkStores<ApplicationDbContext>();

// Авторизации администратора
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("admin", policy =>
        policy.RequireClaim(ClaimTypes.Role, "admin"));
});

// Электронная почта
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddTransient<IEmailSender, NoOpEmailSender>();
}

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeAreaFolder("Admin", "/", "admin");
});

// Регистрация сервисов
builder.Services.AddHttpClient<ICategoryService, ApiCategoryService>(
    options =>
    {
        options.BaseAddress = new Uri(
            "https://localhost:7002/api/Categories/");
    });

builder.Services.AddHttpClient<IProductService, ApiProductService>(
    options =>
    {
        options.BaseAddress = new Uri(
            "https://localhost:7002/api/Teches/");
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

// Аутентификация и авторизация
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
    .WithStaticAssets();
// Инициализация администратора
if (app.Environment.IsDevelopment())
{
    await DbInit.SeedData(app);
}


app.Run();