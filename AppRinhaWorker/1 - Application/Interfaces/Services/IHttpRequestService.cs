using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppRinhaWorker._1___Application.Interfaces.Services
{
    public interface IHttpRequestService
    {
        Task<HttpResponseMessage?> GetAsync(string url);
        Task<HttpResponseMessage?> PostAsync(string url, object? body = null);
        Task<TResponse?> SendAsync<TResponse>(HttpMethod method, string url, object? body = null, CancellationToken cancellationToken = default);
    }
}
