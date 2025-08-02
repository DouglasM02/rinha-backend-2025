using AppRinhaWorker._1___Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AppRinhaWorker._1___Application.Services
{
    public class HttpRequestService : IHttpRequestService
    {
        private readonly HttpClient _httpClient;

        public HttpRequestService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<TResponse?> SendAsync<TResponse>(HttpMethod method, string url, object? body = null, CancellationToken cancellationToken = default)
        {
            var request = new HttpRequestMessage(method, url);

            if (body != null)
            {
                var json = JsonSerializer.Serialize(body);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }

            using var response = await _httpClient.SendAsync(request, cancellationToken);

            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            return JsonSerializer.Deserialize<TResponse>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }

        public async Task<HttpResponseMessage?> PostAsync(string url, object? body = null)
        {
            var content = body is not null ? SetContent(body) : null;

            using var response = await _httpClient.PostAsync(url, content);

            return response;
        }

        public async Task<HttpResponseMessage?> GetAsync(string url)
        {

            using var response = await _httpClient.GetAsync(url);

            return response;
        }

        private HttpContent SetContent(object body)
        {
            var json = JsonSerializer.Serialize(body);
            return new StringContent(json, Encoding.UTF8, "application/json");
        }

    }
}
