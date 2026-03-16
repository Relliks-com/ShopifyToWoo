using Polly;
using Polly.Extensions.Http;
using Polly.Retry;
using System.Net;

namespace ShopifyWooSync.Infrastructure;

public static class RetryPolicy
{
    public static AsyncRetryPolicy<HttpResponseMessage> CreateHttpRetryPolicy() =>
        HttpPolicyExtensions
            .HandleTransientHttpError()
            .OrResult(response =>
                response.StatusCode == HttpStatusCode.TooManyRequests ||
                response.StatusCode == HttpStatusCode.InternalServerError ||
                response.StatusCode == HttpStatusCode.BadGateway ||
                response.StatusCode == HttpStatusCode.ServiceUnavailable)
            .WaitAndRetryAsync(5, attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)));
}
