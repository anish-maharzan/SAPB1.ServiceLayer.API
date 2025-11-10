namespace SAPB1.ServiceLayer.API.Services
{
    public interface IServiceLayerClient : IAsyncDisposable
    {
        Task<T?> GetAsync<T>(string endpoint, string? filter = null, int? top = null, int? skip = null, string? orderBy = null);
        Task<T?> PostAsync<T>(string endpoint, object data);
        Task<T?> PatchAsync<T>(string endpoint, object data);
        Task DeleteAsync(string endpoint);
        Task LogoutAsync();
    }
}