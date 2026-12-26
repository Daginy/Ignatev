using Ignatev.Domain.Entites;
using Ignatev.Domain.Models;
using IgnatevUI.Interfaces;
using System.Net.Http.Json;

namespace IgnatevUI.Services
{
    public class ApiProductService : IProductService
    {
        private readonly HttpClient _httpClient;

        public ApiProductService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Получение списка товаров
        public async Task<ResponseData<List<Tech>>>
            GetProductListAsync(string? category)
        {
            var uri = _httpClient.BaseAddress!;

            // Формирование параметров запроса
            var query = QueryString.Empty;

            if (!string.IsNullOrEmpty(category))
            {
                query = QueryString.Create("category", category);
            }

            // Отправка запроса к API
            using var result = await _httpClient.GetAsync(
                uri + query.Value);

            // Проверка результата
            if (result.IsSuccessStatusCode)
            {
                var response = await result.Content
                    .ReadFromJsonAsync<ResponseData<List<Tech>>>();

                return response ?? ResponseData<List<Tech>>
                    .Error("API вернул пустой ответ");
            }

            return ResponseData<List<Tech>>
                .Error("Ошибка получения товаров из API");
        }

        // Получение товара по Id
        public Task<ResponseData<Tech>> GetProductByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        // Создание товара
        public async Task<ResponseData<Tech>> CreateProductAsync(
     Tech product, IFormFile? formFile)
        {
            // Отправка товара в API
            using var response = await _httpClient.PostAsJsonAsync(
                _httpClient.BaseAddress, product);

            // Проверка успешности создания товара
            if (!response.IsSuccessStatusCode)
            {
                return ResponseData<Tech>.Error(
                    $"Ошибка создания товара: {response.StatusCode}");
            }

            // Получение созданного товара с присвоенным Id
            var tech = await response.Content.ReadFromJsonAsync<Tech>();

            if (tech == null)
            {
                return ResponseData<Tech>.Error(
                    "Не удалось получить созданный товар");
            }

            // Если передано изображение
            if (formFile != null && formFile.Length > 0)
            {
                // Создание содержимого multipart/form-data
                using var content = new MultipartFormDataContent();

                // Создание файлового потока
                var streamContent = new StreamContent(
                    formFile.OpenReadStream());

                // Добавление файла в запрос
                content.Add(streamContent, "image", formFile.FileName);

                // Отправка изображения в API
                using var imageResponse = await _httpClient.PostAsync(
                    tech.Id.ToString(), content);

                // Проверка сохранения изображения
                if (!imageResponse.IsSuccessStatusCode)
                {
                    return ResponseData<Tech>.Error(
                        $"Товар создан, но изображение не сохранено: " +
                        $"{imageResponse.StatusCode}");
                }
            }

            return ResponseData<Tech>.OK(tech);
        }

        // Изменение товара
        public Task UpdateProductAsync(
            int id, Tech product, IFormFile? formFile)
        {
            throw new NotImplementedException();
        }

        // Удаление товара
        public Task DeleteProductAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}