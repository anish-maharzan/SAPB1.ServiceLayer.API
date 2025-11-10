using SAPB1.ServiceLayer.API.Models;
using System.Text.Json;

namespace SAPB1.ServiceLayer.API.Services
{
    public class ServiceLayerClient : IServiceLayerClient
    {
        private readonly HttpClient _httpClient;
        private readonly CompanyConfigurations _companyConfigs;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Dictionary<string, (string SessionId, DateTime Expiration)> _sessions = new();
        private readonly SemaphoreSlim _sessionLock = new(1, 1);
        private bool _disposed;

        public ServiceLayerClient(HttpClient httpClient, CompanyConfigurations companyConfigs, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _companyConfigs = companyConfigs ?? throw new ArgumentNullException(nameof(companyConfigs));
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        }

        private ServiceLayerConfig GetCurrentConfig()
        {
            var companyCode = _httpContextAccessor.HttpContext?.Items["CompanyCode"]?.ToString();
            if (string.IsNullOrEmpty(companyCode) || !_companyConfigs.Companies.TryGetValue(companyCode, out var config))
            {
                throw new InvalidOperationException("Company configuration not found");
            }
            return config;
        }

        private async Task EnsureSessionAsync()
        {
            ThrowIfDisposed();

            var companyCode = _httpContextAccessor.HttpContext?.Items["CompanyCode"]?.ToString();
            if (string.IsNullOrEmpty(companyCode))
                throw new InvalidOperationException("Company code not found in context");

            if (_sessions.TryGetValue(companyCode, out var session) && DateTime.UtcNow < session.Expiration)
            {
                _httpClient.DefaultRequestHeaders.Remove("B1SESSION");
                _httpClient.DefaultRequestHeaders.Add("B1SESSION", session.SessionId);
                return;
            }

            await _sessionLock.WaitAsync();
            try
            {
                if (_sessions.TryGetValue(companyCode, out session) && DateTime.UtcNow < session.Expiration)
                {
                    _httpClient.DefaultRequestHeaders.Remove("B1SESSION");
                    _httpClient.DefaultRequestHeaders.Add("B1SESSION", session.SessionId);
                    return;
                }

                var config = GetCurrentConfig();
                _httpClient.BaseAddress = new Uri(config.ServiceLayerUrl);

                var loginData = new
                {
                    CompanyDB = config.CompanyDB,
                    UserName = config.Username,
                    Password = config.Password
                };

                var response = await _httpClient.PostAsJsonAsync("Login", loginData);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                var loginResponse = JsonSerializer.Deserialize<dynamic>(responseContent);

                var sessionId = loginResponse?.SessionId?.ToString();
                var expiration = DateTime.UtcNow.AddMinutes((int)loginResponse?.SessionTimeout);

                _sessions[companyCode] = (sessionId, expiration);

                _httpClient.DefaultRequestHeaders.Remove("B1SESSION");
                _httpClient.DefaultRequestHeaders.Add("B1SESSION", sessionId);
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
            var companyCode = _httpContextAccessor.HttpContext?.Items["CompanyCode"]?.ToString();
            if (string.IsNullOrEmpty(companyCode) || !_sessions.TryGetValue(companyCode, out var session) || string.IsNullOrEmpty(session.SessionId))
                return;

            try
            {
                var config = GetCurrentConfig();
                _httpClient.BaseAddress = new Uri(config.ServiceLayerUrl);

                _httpClient.DefaultRequestHeaders.Remove("B1SESSION");
                _httpClient.DefaultRequestHeaders.Add("B1SESSION", session.SessionId);

                var response = await _httpClient.PostAsync("Logout", null);
                response.EnsureSuccessStatusCode();
            }
            finally
            {
                _sessions.Remove(companyCode);
                _httpClient.DefaultRequestHeaders.Remove("B1SESSION");
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_disposed)
                return;

            try
            {
                foreach (var companyCode in _sessions.Keys.ToList())
                {
                    if (_httpContextAccessor.HttpContext != null)
                    {
                        _httpContextAccessor.HttpContext.Items["CompanyCode"] = companyCode;
                    }
                    await LogoutAsync().ConfigureAwait(false);
                }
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