using ShopifyWooSync.Application.Interfaces;
using ShopifyWooSync.Application.Services;
using ShopifyWooSync.Configuration;
using ShopifyWooSync.Models.ShopifyModels;
using ShopifyWooSync.Models.SyncModels;
using ShopifyWooSync.Models.WooModels;
using ShopifyWooSync.Services;

namespace ShopifyWooSync.Tests;

public class SyncOrchestratorTests
{
    [Fact]
    public async Task CategoryImport_Should_Create_Category_And_Assign_Products()
    {
        var shopify = new FakeShopifyService();
        var woo = new FakeWooService();
        var mapper = new ProductMapper();
        var settings = new ApiSettings { Sync = new SyncSettings { MaxParallelism = 1 } };
        var sut = new SyncOrchestrator(shopify, woo, mapper, settings);

        var result = await sut.SyncCollectionAsync(new SyncRequest { CollectionUrl = "https://x.myshopify.com/collections/summer" }, CancellationToken.None);

        Assert.Equal(1, result.ImportedProducts);
        Assert.Equal("Summer", result.Collection);
        Assert.Equal(1, woo.CreatedCategories);
    }

    [Fact]
    public void CollectionParsing_Should_Parse_Handle()
    {
        var parsed = SyncOrchestrator.ParseCollectionHandle("https://x.myshopify.com/collections/new-arrivals");
        Assert.Equal("new-arrivals", parsed);
    }

    private sealed class FakeShopifyService : IShopifyService
    {
        public Task<ShopifyCollection?> GetCollectionByHandleAsync(string handle, CancellationToken cancellationToken) =>
            Task.FromResult<ShopifyCollection?>(new ShopifyCollection { Id = 10, Title = "Summer", Handle = handle });

        public Task<IReadOnlyList<ShopifyProduct>> GetProductsByCollectionIdAsync(long collectionId, int? maxProducts, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<ShopifyProduct>>([
                new ShopifyProduct
                {
                    Id = 100,
                    Title = "Hat",
                    Handle = "hat",
                    Variants = [new ShopifyVariant { Sku = "HAT-1", Price = "10" }]
                }
            ]);
    }

    private sealed class FakeWooService : IWooCommerceService
    {
        public int CreatedCategories { get; private set; }

        public Task<bool> CreateVariationAsync(long productId, WooVariationRequest request, CancellationToken cancellationToken) => Task.FromResult(true);

        public Task<WooProductResponse?> CreateProductAsync(WooProductRequest request, CancellationToken cancellationToken) =>
            Task.FromResult<WooProductResponse?>(new WooProductResponse { Id = 77, Sku = request.Sku });

        public Task<long> EnsureCategoryAsync(string name, string slug, CancellationToken cancellationToken)
        {
            CreatedCategories++;
            return Task.FromResult(5L);
        }

        public Task<bool> ProductExistsBySkuAsync(string sku, CancellationToken cancellationToken) => Task.FromResult(false);
    }
}
