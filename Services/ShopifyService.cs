using System.Net.Http.Headers;
using System.Text.Json;
using ShopifyWooSync.Application.Interfaces;
using ShopifyWooSync.Configuration;
using ShopifyWooSync.Infrastructure;
using ShopifyWooSync.Models.ShopifyModels;

namespace ShopifyWooSync.Services;

public sealed class ShopifyService : IShopifyService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly HttpClient _httpClient;
    private readonly ApiSettings _settings;
    private readonly RequestThrottler _throttler;

    public ShopifyService(HttpClient httpClient, ApiSettings settings, RequestThrottler throttler)
    {
        _httpClient = httpClient;
        _settings = settings;
        _throttler = throttler;

        if (!string.IsNullOrWhiteSpace(settings.Shopify.AccessToken))
        {
            _httpClient.DefaultRequestHeaders.Remove("X-Shopify-Access-Token");
            _httpClient.DefaultRequestHeaders.Add("X-Shopify-Access-Token", settings.Shopify.AccessToken);
        }

        _httpClient.DefaultRequestHeaders.Accept.Clear();
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<ShopifyCollection?> GetCollectionByHandleAsync(string handle, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(handle))
        {
            return null;
        }

        await _throttler.WaitAsync(cancellationToken);
        var response = await _httpClient.GetAsync($"custom_collections.json?handle={Uri.EscapeDataString(handle)}", cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        var payload = JsonSerializer.Deserialize<ShopifyCollectionsResponse>(json, JsonOptions);

        return payload?.Collections?.FirstOrDefault();
    }

    public async Task<IReadOnlyList<ShopifyProduct>> GetProductsByCollectionIdAsync(long collectionId, int? maxProducts, CancellationToken cancellationToken)
    {
        var pageSize = PaginationHelper.ClampPageSize(_settings.Sync.ShopifyPageSize);
        var page = 1;
        var results = new List<ShopifyProduct>();

        while (true)
        {
            var remaining = PaginationHelper.CalculateRemaining(results.Count, maxProducts);
            if (remaining <= 0)
            {
                break;
            }

            var limit = Math.Min(pageSize, remaining);
            await _throttler.WaitAsync(cancellationToken);

            var response = await _httpClient.GetAsync($"products.json?collection_id={collectionId}&limit={limit}&page={page}", cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var payload = JsonSerializer.Deserialize<ShopifyProductsResponse>(json, JsonOptions);
            var products = payload?.Products ?? [];

            if (products.Count == 0)
            {
                break;
            }

            results.AddRange(products);
            if (products.Count < limit)
            {
                break;
            }

            page++;
        }

        return results;
    }
}
