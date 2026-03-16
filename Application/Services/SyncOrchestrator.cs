using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using ShopifyWooSync.Application.Interfaces;
using ShopifyWooSync.Configuration;
using ShopifyWooSync.Models.ShopifyModels;
using ShopifyWooSync.Models.SyncModels;

namespace ShopifyWooSync.Application.Services;

public sealed class SyncOrchestrator : ISyncOrchestrator
{
    private readonly IShopifyService _shopifyService;
    private readonly IWooCommerceService _wooCommerceService;
    private readonly IProductMapper _mapper;
    private readonly ApiSettings _settings;

    public SyncOrchestrator(
        IShopifyService shopifyService,
        IWooCommerceService wooCommerceService,
        IProductMapper mapper,
        ApiSettings settings)
    {
        _shopifyService = shopifyService;
        _wooCommerceService = wooCommerceService;
        _mapper = mapper;
        _settings = settings;
    }

    public async Task<SyncResponse> SyncCollectionAsync(SyncRequest request, CancellationToken cancellationToken)
    {
        var response = new SyncResponse();
        var collectionHandle = ParseCollectionHandle(request?.CollectionUrl ?? string.Empty);
        if (string.IsNullOrWhiteSpace(collectionHandle))
        {
            response.Errors.Add("Invalid collection URL. Expected '/collections/{handle}'.");
            return response;
        }

        var collection = await _shopifyService.GetCollectionByHandleAsync(collectionHandle, cancellationToken);
        if (collection is null || collection.Id <= 0)
        {
            response.Errors.Add("Collection not found in Shopify.");
            return response;
        }

        response.Collection = collection.Title ?? collectionHandle;
        var products = await _shopifyService.GetProductsByCollectionIdAsync(collection.Id, request?.Limit, cancellationToken);
        response.RetrievedProducts = products.Count;

        var categoryId = await _wooCommerceService.EnsureCategoryAsync(collection.Title ?? collectionHandle, collection.Handle ?? collectionHandle, cancellationToken);

        var imported = 0;
        var duplicates = 0;
        var errors = new ConcurrentBag<string>();

        await Parallel.ForEachAsync(products, new ParallelOptions
        {
            MaxDegreeOfParallelism = Math.Max(1, _settings.Sync.MaxParallelism),
            CancellationToken = cancellationToken
        }, async (product, ct) =>
        {
            var result = await ProcessProductAsync(product, categoryId, ct);
            if (result.Success)
            {
                Interlocked.Increment(ref imported);
            }
            else if (result.IsDuplicate)
            {
                Interlocked.Increment(ref duplicates);
            }
            else if (!string.IsNullOrWhiteSpace(result.Error))
            {
                errors.Add(result.Error);
            }
        });

        response.ImportedProducts = imported;
        response.SkippedDuplicates = duplicates;
        response.Errors = errors.ToList();

        return response;
    }

    private async Task<SyncItemResult> ProcessProductAsync(ShopifyProduct product, long categoryId, CancellationToken cancellationToken)
    {
        if (product is null || product.Id <= 0 || string.IsNullOrWhiteSpace(product.Title))
        {
            return new SyncItemResult { Error = "Invalid product payload received from Shopify." };
        }

        var mappedProduct = _mapper.MapProduct(product, categoryId);
        var primarySku = mappedProduct?.Sku ?? string.Empty;

        if (!string.IsNullOrWhiteSpace(primarySku) && await _wooCommerceService.ProductExistsBySkuAsync(primarySku, cancellationToken))
        {
            return new SyncItemResult { IsDuplicate = true };
        }

        var created = await _wooCommerceService.CreateProductAsync(mappedProduct ?? new(), cancellationToken);
        if (created is null || created.Id <= 0)
        {
            return new SyncItemResult { Error = $"Failed to create product '{product?.Title ?? string.Empty}'." };
        }

        var variations = _mapper.MapVariants(product);
        foreach (var variation in variations ?? [])
        {
            if (variation?.Attributes?.Any(a => string.IsNullOrWhiteSpace(a?.Name) || string.IsNullOrWhiteSpace(a?.Option)) == true)
            {
                return new SyncItemResult { Error = $"Variant attribute mismatch for product '{product?.Title ?? string.Empty}'." };
            }

            if (!string.IsNullOrWhiteSpace(variation?.Sku) && await _wooCommerceService.ProductExistsBySkuAsync(variation.Sku, cancellationToken))
            {
                continue;
            }

            await _wooCommerceService.CreateVariationAsync(created.Id, variation ?? new(), cancellationToken);
        }

        return new SyncItemResult { Success = true };
    }

    internal static string ParseCollectionHandle(string collectionUrl)
    {
        if (string.IsNullOrWhiteSpace(collectionUrl))
        {
            return string.Empty;
        }

        var match = Regex.Match(collectionUrl, @"/collections/(?<handle>[a-zA-Z0-9-_]+)", RegexOptions.IgnoreCase);
        return match.Success ? match.Groups["handle"].Value : string.Empty;
    }
}
