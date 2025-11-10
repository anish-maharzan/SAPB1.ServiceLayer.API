using Microsoft.Extensions.Options;
using SAPB1.ServiceLayer.API.Models;
using System.Text.Json;

namespace SAPB1.ServiceLayer.API.Services
{
    public class ServiceLayerClient : IServiceLayerClient
    {
        private readonly HttpClient _httpClient;
        private readonly ServiceLayerConfig _config;
        private string? _sessionId;
        private DateTime _sessionExpiration;
        private readonly SemaphoreSlim _sessionLock = new(1, 1);
        private bool _disposed;

        public ServiceLayerClient(HttpClient httpClient, IOptions<ServiceLayerConfig> config)
        {
            _config = config.Value ?? throw new ArgumentNullException(nameof(config));
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));

            _httpClient.BaseAddress = new Uri(_config.ServiceLayerUrl);
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        }

        private async Task EnsureSessionAsync()
        {
            ThrowIfDisposed();

            if (!string.IsNullOrEmpty(_sessionId) && DateTime.UtcNow < _sessionExpiration)
                return;

            await _sessionLock.WaitAsync();
            try
            {
                if (!string.IsNullOrEmpty(_sessionId) && DateTime.UtcNow < _sessionExpiration)
                    return;

                var loginData = new
                {
                    CompanyDB = _config.CompanyDB,
                    UserName = _config.Username,
                    Password = _config.Password
                };

                var response = await _httpClient.PostAsJsonAsync("Login", loginData);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                var loginResponse = JsonSerializer.Deserialize<dynamic>(responseContent);

                _sessionId = loginResponse?.SessionId;
                _sessionExpiration = DateTime.UtcNow.AddMinutes((int)loginResponse?.SessionTimeout);

                _httpClient.DefaultRequestHeaders.Remove("B1SESSION");
                _httpClient.DefaultRequestHeaders.Add("B1SESSION", _sessionId);
            }
            finally
            {
                _sessionLock.Release();
            }
        }

        public async Task<T?> GetAsync<T>(string endpoint, string? filter = null, int? top = null, int? skip = null, string? orderBy = null)
        {
            ThrowIfDisposed();
            ArgumentNullException.ThrowIfNull(endpoint);

            await EnsureSessionAsync();

            var query = new List<string>();
            if (!string.IsNullOrEmpty(filter)) query.Add($"$filter={Uri.EscapeDataString(filter)}");
            if (top.HasValue) query.Add($"$top={top}");
            if (skip.HasValue) query.Add($"$skip={skip}");
            if (!string.IsNullOrEmpty(orderBy)) query.Add($"$orderby={Uri.EscapeDataString(orderBy)}");

            var url = endpoint + (query.Any() ? "?" + string.Join("&", query) : "");
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task<T?> PostAsync<T>(string endpoint, object data)
        {
            ThrowIfDisposed();
            ArgumentNullException.ThrowIfNull(endpoint);
            ArgumentNullException.ThrowIfNull(data);

            await EnsureSessionAsync();

            var response = await _httpClient.PostAsJsonAsync(endpoint, data);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task<T?> PatchAsync<T>(string endpoint, object data)
        {
            ThrowIfDisposed();
            ArgumentNullException.ThrowIfNull(endpoint);
            ArgumentNullException.ThrowIfNull(data);

            await EnsureSessionAsync();

            var request = new HttpRequestMessage(new HttpMethod("PATCH"), endpoint)
            {
                Content = JsonContent.Create(data)
            };

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task DeleteAsync(string endpoint)
        {
            ThrowIfDisposed();
            ArgumentNullException.ThrowIfNull(endpoint);

            await EnsureSessionAsync();

            var response = await _httpClient.DeleteAsync(endpoint);
            response.EnsureSuccessStatusCode();
        }

        public async Task LogoutAsync()
        {
            if (string.IsNullOrEmpty(_sessionId))
                return;

            try
            {
                var response = await _httpClient.PostAsync("Logout", null);
                response.EnsureSuccessStatusCode();
            }
            finally
            {
                _sessionId = null;
                _sessionExpiration = DateTime.MinValue;
                _httpClient.DefaultRequestHeaders.Remove("Cookie");
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_disposed)
                return;

            try
            {
                await LogoutAsync().ConfigureAwait(false);
            }
            finally
            {
                _sessionLock.Dispose();
                _disposed = true;
            }
            GC.SuppressFinalize(this);
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(ServiceLayerClient));
        }
    }
}