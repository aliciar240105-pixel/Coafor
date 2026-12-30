using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Maui.Storage;

namespace Coafor.Mobile.Services
{
    public class AuthService
    {
        private readonly HttpClient _client;

        public string Role { get; private set; } = "";

        public bool IsAdministrator =>
            Role == "Administrator";

        public AuthService(HttpClient client)
        {
            _client = client;
        }

        public async Task LoginAsync(
            string email, string password)
        {
            var response = await _client.PostAsJsonAsync(
                "/api/auth/login",
                new { email, password });

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    "Autentificarea a eșuat. Verifică datele introduse.");
            }

            var result = await response.Content
                .ReadFromJsonAsync<LoginResponse>();

            if (result == null ||
                string.IsNullOrWhiteSpace(result.Token))
            {
                throw new Exception(
                    "Serverul nu a returnat un token valid.");
            }

            if (result.Role != "Administrator" &&
                result.Role != "Client")
            {
                throw new Exception("Rol necunoscut.");
            }

            await SecureStorage.Default.SetAsync(
                "auth_role", result.Role);

            await SaveTokenAsync(result.Token);

            Role = result.Role;
        }

        public async Task RegisterAsync(
            string firstName,
            string lastName,
            string phone,
            string email,
            string password)
        {
            var response = await _client.PostAsJsonAsync(
                "/api/auth/register",
                new
                {
                    firstName,
                    lastName,
                    phone,
                    email,
                    password
                });

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    "Înregistrarea nu a reușit. Verifică datele introduse.");
            }
        }

        public async Task SaveTokenAsync(string token)
        {
            await SecureStorage.Default.SetAsync(
                "auth_token", token);

            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<bool> IsLoggedInAsync()
        {
            var token = await SecureStorage.Default
                .GetAsync("auth_token");

            var role = await SecureStorage.Default
                .GetAsync("auth_role");

            if (string.IsNullOrWhiteSpace(token) ||
                IsTokenExpired(token) ||
                (role != "Administrator" && role != "Client"))
            {
                Logout();
                return false;
            }

            Role = role;

            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            return true;
        }

        private bool IsTokenExpired(string token)
        {
            try
            {
                var parts = token.Split('.');

                if (parts.Length != 3)
                    return true;

                string payload = parts[1]
                    .Replace('-', '+')
                    .Replace('_', '/');

                payload = payload.PadRight(
                    ((payload.Length + 3) / 4) * 4, '=');

                byte[] bytes =
                    Convert.FromBase64String(payload);

                using var document =
                    JsonDocument.Parse(bytes);

                if (!document.RootElement.TryGetProperty(
                    "exp", out var expiration))
                {
                    return true;
                }

                long seconds = expiration.GetInt64();

                return DateTimeOffset.UtcNow >=
                    DateTimeOffset.FromUnixTimeSeconds(seconds);
            }
            catch
            {
                return true;
            }
        }

        public void Logout()
        {
            SecureStorage.Default.Remove("auth_token");
            SecureStorage.Default.Remove("auth_role");

            _client.DefaultRequestHeaders.Authorization = null;

            Role = "";
        }

        public class LoginResponse
        {
            public string Token { get; set; } = "";
            public string Role { get; set; } = "";
        }
    }
}
