using ShopifyWooSync.Models.SyncModels;

namespace ShopifyWooSync.Application.Interfaces;

public interface ISyncOrchestrator
{
    Task<SyncResponse> SyncCollectionAsync(SyncRequest request, CancellationToken cancellationToken);
}
