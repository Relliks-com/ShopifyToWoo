using System.Threading.RateLimiting;

namespace ShopifyWooSync.Infrastructure;

public sealed class RequestThrottler : IAsyncDisposable
{
    private readonly RateLimiter _rateLimiter;

    public RequestThrottler(int requestsPerSecond)
    {
        _rateLimiter = new FixedWindowRateLimiter(new FixedWindowRateLimiterOptions
        {
            PermitLimit = Math.Max(1, requestsPerSecond),
            Window = TimeSpan.FromSeconds(1),
            QueueLimit = 200,
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            AutoReplenishment = true
        });
    }

    public async Task WaitAsync(CancellationToken cancellationToken)
    {
        using var lease = await _rateLimiter.AcquireAsync(1, cancellationToken);
        if (!lease.IsAcquired)
        {
            throw new InvalidOperationException("Could not acquire request permit.");
        }
    }

    public ValueTask DisposeAsync() => _rateLimiter.DisposeAsync();
}
