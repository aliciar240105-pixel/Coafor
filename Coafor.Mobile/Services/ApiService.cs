using System.Net.Http;
using System.Net.Http.Json;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coafor.Mobile.Services
{
    public class ApiService
    {
        private readonly HttpClient _client;

        public ApiService(HttpClient client)
        {
            _client = client;
        }

        public async Task<List<T>> GetAllAsync<T>(string endpoint)
        {
            return await _client.GetFromJsonAsync<List<T>>(endpoint)
                ?? new List<T>();
        }

        public async Task<T?> GetAsync<T>(string endpoint)
        {
            return await _client.GetFromJsonAsync<T>(endpoint);
        }

        public async Task AddAsync<T>(string endpoint, T item)
        {
            var response = await _client.PostAsJsonAsync(endpoint, item);
            response.EnsureSuccessStatusCode();
        }

        public async Task UpdateAsync<T>(string endpoint, T item)
        {
            var response = await _client.PutAsJsonAsync(endpoint, item);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteAsync(string endpoint)
        {
            var response = await _client.DeleteAsync(endpoint);
            response.EnsureSuccessStatusCode();
        }
    }
}
