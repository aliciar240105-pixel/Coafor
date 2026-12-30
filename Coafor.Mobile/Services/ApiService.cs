using System.Net;
using System.Net.Http;
using System.Net.Http.Json;

namespace Coafor.Mobile.Services
{
    public class ApiService
    {
        private readonly HttpClient _client;
        private readonly AuthService _authService;

        public ApiService(
            HttpClient client,
            AuthService authService)
        {
            _client = client;
            _authService = authService;
        }

        private async Task CheckAccessAsync(
            string endpoint, string method)
        {
            if (!await _authService.IsLoggedInAsync())
            {
                await RedirectToLoginAsync();

                throw new UnauthorizedAccessException(
                    "Sesiunea a expirat. Autentifică-te din nou.");
            }

            if (_authService.IsAdministrator)
                return;

            string path = endpoint.Trim('/').ToLowerInvariant();

            bool isRead = method == "GET";

            bool adminOnly =
                path.StartsWith("api/employees") ||
                path.StartsWith("api/categories") ||
                path.StartsWith("api/services");

            if (adminOnly && !isRead)
            {
                throw new UnauthorizedAccessException(
                    "Operațiunea este permisă doar administratorului.");
            }

            if (path.StartsWith("api/clients") &&
                (method == "POST" || method == "DELETE"))
            {
                throw new UnauthorizedAccessException(
                    "Nu ai permisiunea necesară.");
            }
        }

        private async Task RedirectToLoginAsync()
        {
            _authService.Logout();

            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                if (Shell.Current != null)
                {
                    await Shell.Current.GoToAsync("//LoginPage");
                }
            });
        }

        private async Task CheckResponseAsync(
            HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
                return;

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                await RedirectToLoginAsync();

                throw new UnauthorizedAccessException(
                    "Sesiunea a expirat. Autentifică-te din nou.");
            }

            string message = response.StatusCode switch
            {
                HttpStatusCode.BadRequest =>
                    "Datele introduse nu sunt valide.",

                HttpStatusCode.Forbidden =>
                    "Nu ai permisiunea necesară.",

                HttpStatusCode.NotFound =>
                    "Înregistrarea nu a fost găsită.",

                HttpStatusCode.Conflict =>
                    "Operațiunea nu poate fi efectuată din cauza unui conflict.",

                _ => "A apărut o eroare de comunicare cu serverul."
            };

            throw new HttpRequestException(message);
        }

        public async Task<List<T>> GetAllAsync<T>(
            string endpoint)
        {
            await CheckAccessAsync(endpoint, "GET");

            using var response =
                await _client.GetAsync(endpoint);

            await CheckResponseAsync(response);

            return await response.Content
                .ReadFromJsonAsync<List<T>>()
                ?? new List<T>();
        }

        public async Task<T?> GetAsync<T>(
            string endpoint)
        {
            await CheckAccessAsync(endpoint, "GET");

            using var response =
                await _client.GetAsync(endpoint);

            await CheckResponseAsync(response);

            return await response.Content
                .ReadFromJsonAsync<T>();
        }

        public async Task AddAsync<T>(
            string endpoint, T item)
        {
            await CheckAccessAsync(endpoint, "POST");

            using var response =
                await _client.PostAsJsonAsync(endpoint, item);

            await CheckResponseAsync(response);
        }

        public async Task UpdateAsync<T>(
            string endpoint, T item)
        {
            await CheckAccessAsync(endpoint, "PUT");

            using var response =
                await _client.PutAsJsonAsync(endpoint, item);

            await CheckResponseAsync(response);
        }

        public async Task DeleteAsync(string endpoint)
        {
            await CheckAccessAsync(endpoint, "DELETE");

            using var response =
                await _client.DeleteAsync(endpoint);

            await CheckResponseAsync(response);
        }
    }
}
