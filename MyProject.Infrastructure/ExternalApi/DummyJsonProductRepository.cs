using MyProject.Application.ExternalApi;
using MyProject.Application;
using System.Net.Http.Json;
using System.Net;

namespace MyProject.Infrastructure.ExternalApi
{
    public class DummyJsonProductRepository : IDummyJsonProductRepository
    {
        private readonly HttpClient _httpClient;

        public DummyJsonProductRepository(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<DummyJsonProduct>> GetAllAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<DummyJsonProductsResponse>(
                "products");

            return response?.Products ?? new List<DummyJsonProduct>();
        }

        public async Task<DummyJsonProduct?> GetByIdAsync(int id)
        {
            using var response = await _httpClient.GetAsync($"products/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<DummyJsonProduct>();
        }
    }
}



