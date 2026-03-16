namespace ShopifyWooSync.Models.SyncModels;

public sealed class SyncRequest
{
    public string CollectionUrl { get; set; } = string.Empty;
    public int? Limit { get; set; }
}

public sealed class SyncResponse
{
    public string Collection { get; set; } = string.Empty;
    public int RetrievedProducts { get; set; }
    public int ImportedProducts { get; set; }
    public int SkippedDuplicates { get; set; }
    public List<string> Errors { get; set; } = [];
}

public sealed class SyncItemResult
{
    public bool Success { get; set; }
    public bool IsDuplicate { get; set; }
    public string Error { get; set; } = string.Empty;
}
