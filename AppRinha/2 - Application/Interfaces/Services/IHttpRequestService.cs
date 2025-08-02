
namespace AppRinha._2___Application.Interfaces.Services
{
    public interface IHttpRequestService
    {
        Task<HttpResponseMessage?> GetAsync(string url);
        Task<HttpResponseMessage?> PostAsync(string url, object? body = null);
        Task<TResponse?> SendAsync<TResponse>(HttpMethod method, string url, object? body = null, CancellationToken cancellationToken = default);
    }
}
