using System.Net.Http;
using System.Net.Http.Headers;
using Microsoft.Maui.Storage;

namespace Coafor.Mobile.Services
{
    public class AuthService
    {
        private readonly HttpClient _client;

        public AuthService(HttpClient client)
        {
            _client = client;
        }

        public async Task SaveTokenAsync(string token)
        {
            await SecureStorage.Default.SetAsync("auth_token", token);

            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<bool> IsLoggedInAsync()
        {
            var token = await SecureStorage.Default.GetAsync("auth_token");

            if (string.IsNullOrEmpty(token))
                return false;

            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            return true;
        }

        public void Logout()
        {
            SecureStorage.Default.Remove("auth_token");
            _client.DefaultRequestHeaders.Authorization = null;
        }
    }
}
