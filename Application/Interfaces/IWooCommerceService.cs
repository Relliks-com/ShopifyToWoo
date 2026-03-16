using ShopifyWooSync.Models.WooModels;

namespace ShopifyWooSync.Application.Interfaces;

public interface IWooCommerceService
{
    Task<long> EnsureCategoryAsync(string name, string slug, CancellationToken cancellationToken);
    Task<bool> ProductExistsBySkuAsync(string sku, CancellationToken cancellationToken);
    Task<WooProductResponse?> CreateProductAsync(WooProductRequest request, CancellationToken cancellationToken);
    Task<bool> CreateVariationAsync(long productId, WooVariationRequest request, CancellationToken cancellationToken);
}
