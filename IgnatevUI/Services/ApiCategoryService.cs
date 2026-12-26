using Ignatev.Domain.Entites;
using Ignatev.Domain.Models;
using IgnatevUI.Interfaces;
using System.Net.Http.Json;

namespace IgnatevUI.Services
{
    public class ApiCategoryService : ICategoryService
    {
        private readonly HttpClient _httpClient;

        public ApiCategoryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            var result = await _httpClient.GetAsync(
                _httpClient.BaseAddress);

            if (result.IsSuccessStatusCode)
            {
                var response = await result.Content
                    .ReadFromJsonAsync<ResponseData<List<Category>>>();

                return response ?? ResponseData<List<Category>>
                    .Error("API вернул пустой ответ");
            }

            return ResponseData<List<Category>>
                .Error("Ошибка получения категорий из API");
        }
    }
}