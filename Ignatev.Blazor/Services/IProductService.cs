namespace Ignatev.Blazor.Services
{
    public interface IProductService<T> where T : class
    {
        // Событие изменения списка
        event Action? ListChanged;

        // Список товаров
        IEnumerable<T> Products { get; }

        // Номер текущей страницы
        int CurrentPage { get; }

        // Общее количество страниц
        int TotalPages { get; }

        // Получение списка товаров
        Task GetProducts(int pageNo = 1, int pageSize = 3);
    }
}