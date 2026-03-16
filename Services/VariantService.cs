using ShopifyWooSync.Application.Interfaces;
using ShopifyWooSync.Models.WooModels;

namespace ShopifyWooSync.Services;

public sealed class VariantService
{
    private readonly IWooCommerceService _wooCommerceService;

    public VariantService(IWooCommerceService wooCommerceService)
    {
        _wooCommerceService = wooCommerceService;
    }

    public async Task<int> CreateVariantsAsync(long productId, IReadOnlyList<WooVariationRequest> variations, CancellationToken cancellationToken)
    {
        var created = 0;
        foreach (var variation in variations ?? [])
        {
            var success = await _wooCommerceService.CreateVariationAsync(productId, variation ?? new WooVariationRequest(), cancellationToken);
            if (success)
            {
                created++;
            }
        }

        return created;
    }
}
