using ShopifyWooSync.Models.ShopifyModels;

namespace ShopifyWooSync.Application.Interfaces;

public interface IShopifyService
{
    Task<ShopifyCollection?> GetCollectionByHandleAsync(string handle, CancellationToken cancellationToken);
    Task<IReadOnlyList<ShopifyProduct>> GetProductsByCollectionIdAsync(long collectionId, int? maxProducts, CancellationToken cancellationToken);
}
