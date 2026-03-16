using ShopifyWooSync.Models.ShopifyModels;
using ShopifyWooSync.Models.WooModels;

namespace ShopifyWooSync.Application.Interfaces;

public interface IProductMapper
{
    WooProductRequest MapProduct(ShopifyProduct product, long categoryId);
    IReadOnlyList<WooVariationRequest> MapVariants(ShopifyProduct product);
}
