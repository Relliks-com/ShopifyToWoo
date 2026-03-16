using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using ShopifyWooSync.Application.Interfaces;
using ShopifyWooSync.Infrastructure;
using ShopifyWooSync.Models.WooModels;

namespace ShopifyWooSync.Services;

public sealed class WooCommerceService : IWooCommerceService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly HttpClient _httpClient;
    private readonly RequestThrottler _throttler;

    public WooCommerceService(HttpClient httpClient, RequestThrottler throttler)
    {
        _httpClient = httpClient;
        _throttler = throttler;
        _httpClient.DefaultRequestHeaders.Accept.Clear();
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<long> EnsureCategoryAsync(string name, string slug, CancellationToken cancellationToken)
    {
        var safeSlug = string.IsNullOrWhiteSpace(slug) ? name.ToLowerInvariant().Replace(' ', '-') : slug;

        await _throttler.WaitAsync(cancellationToken);
        var listResponse = await _httpClient.GetAsync($"products/categories?slug={Uri.EscapeDataString(safeSlug)}", cancellationToken);
        listResponse.EnsureSuccessStatusCode();

        var body = await listResponse.Content.ReadAsStringAsync(cancellationToken);
        var existing = JsonSerializer.Deserialize<List<WooCategoryResponse>>(body, JsonOptions) ?? [];
        var category = existing.FirstOrDefault();
        if (category is not null)
        {
            return category.Id;
        }

        var request = new WooCategoryRequest { Name = name ?? string.Empty, Slug = safeSlug };
        var createResponse = await SendJsonAsync(HttpMethod.Post, "products/categories", request, cancellationToken);

        if (createResponse.StatusCode == HttpStatusCode.BadRequest)
        {
            // slug already exists fallback re-query
            await _throttler.WaitAsync(cancellationToken);
            var retryListResponse = await _httpClient.GetAsync($"products/categories?slug={Uri.EscapeDataString(safeSlug)}", cancellationToken);
            retryListResponse.EnsureSuccessStatusCode();
            var retryBody = await retryListResponse.Content.ReadAsStringAsync(cancellationToken);
            var retryExisting = JsonSerializer.Deserialize<List<WooCategoryResponse>>(retryBody, JsonOptions) ?? [];
            return retryExisting.FirstOrDefault()?.Id ?? 0;
        }

        createResponse.EnsureSuccessStatusCode();
        var created = JsonSerializer.Deserialize<WooCategoryResponse>(await createResponse.Content.ReadAsStringAsync(cancellationToken), JsonOptions);
        return created?.Id ?? 0;
    }

    public async Task<bool> ProductExistsBySkuAsync(string sku, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            return false;
        }

        await _throttler.WaitAsync(cancellationToken);
        var response = await _httpClient.GetAsync($"products?sku={Uri.EscapeDataString(sku)}", cancellationToken);
        response.EnsureSuccessStatusCode();

        var payload = JsonSerializer.Deserialize<List<WooProductResponse>>(await response.Content.ReadAsStringAsync(cancellationToken), JsonOptions) ?? [];
        return payload.Any();
    }

    public async Task<WooProductResponse?> CreateProductAsync(WooProductRequest request, CancellationToken cancellationToken)
    {
        var response = await SendJsonAsync(HttpMethod.Post, "products", request, cancellationToken);
        response.EnsureSuccessStatusCode();

        return JsonSerializer.Deserialize<WooProductResponse>(await response.Content.ReadAsStringAsync(cancellationToken), JsonOptions);
    }

    public async Task<bool> CreateVariationAsync(long productId, WooVariationRequest request, CancellationToken cancellationToken)
    {
        var response = await SendJsonAsync(HttpMethod.Post, $"products/{productId}/variations", request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    private async Task<HttpResponseMessage> SendJsonAsync(HttpMethod method, string path, object payload, CancellationToken cancellationToken)
    {
        await _throttler.WaitAsync(cancellationToken);
        var json = JsonSerializer.Serialize(payload);
        using var request = new HttpRequestMessage(method, path)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        return await _httpClient.SendAsync(request, cancellationToken);
    }
}
