using ShopifyWooSync.Application.Interfaces;

namespace ShopifyWooSync.Services;

public sealed class CategoryService
{
    private readonly IWooCommerceService _wooCommerceService;

    public CategoryService(IWooCommerceService wooCommerceService)
    {
        _wooCommerceService = wooCommerceService;
    }

    public Task<long> EnsureCategoryAsync(string name, string slug, CancellationToken cancellationToken) =>
        _wooCommerceService.EnsureCategoryAsync(name, slug, cancellationToken);
}
