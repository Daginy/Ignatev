using Ignatev.Domain.Entites;
using Ignatev.Domain.Models;
using System.Net.Http.Json;

namespace Ignatev.Blazor.Services
{
    public class ApiProductService : IProductService<Tech>
    {
        private readonly HttpClient _httpClient;

        // Список товаров
        private List<Tech> _teches = new List<Tech>();

        // Текущая страница
        private int _currentPage = 1;

        // Общее количество страниц
        private int _totalPages = 1;

        // Свойства
        public IEnumerable<Tech> Products => _teches;

        public int CurrentPage => _currentPage;

        public int TotalPages => _totalPages;

        // Событие изменения списка
        public event Action? ListChanged;

        // Конструктор
        public ApiProductService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Получение товаров
        public async Task GetProducts(int pageNo = 1, int pageSize = 3)
        {
            if (pageSize < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(pageSize));
            }

            // Отправка запроса к API
            using var result = await _httpClient.GetAsync(
                _httpClient.BaseAddress);

            if (result.IsSuccessStatusCode)
            {
                // Получение данных из JSON
                var responseData = await result.Content
                    .ReadFromJsonAsync<ResponseData<List<Tech>>>();

                if (responseData?.Success == true &&
                    responseData.Data != null &&
                    responseData.Data.Count > 0)
                {
                    // Вычисление количества страниц
                    _totalPages = (int)Math.Ceiling(
                        responseData.Data.Count / (double)pageSize);

                    // Установка текущей страницы
                    _currentPage = Math.Clamp(pageNo, 1, _totalPages);

                    // Получение товаров текущей страницы
                    _teches = responseData.Data
                        .Skip((_currentPage - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();

                    // Уведомление об изменении списка
                    ListChanged?.Invoke();

                    return;
                }
            }

            // Если данные отсутствуют
            _teches = new List<Tech>();
            _currentPage = 1;
            _totalPages = 0;

            ListChanged?.Invoke();
        }
    }
}