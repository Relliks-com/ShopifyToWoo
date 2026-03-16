namespace ShopifyWooSync.Configuration;

public sealed class ApiSettings
{
    public ShopifySettings Shopify { get; set; } = new();
    public WooCommerceSettings WooCommerce { get; set; } = new();
    public SyncSettings Sync { get; set; } = new();
}

public sealed class ShopifySettings
{
    public string Store { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
    public string ApiVersion { get; set; } = "2026-01";
}

public sealed class WooCommerceSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public string ConsumerKey { get; set; } = string.Empty;
    public string ConsumerSecret { get; set; } = string.Empty;
}

public sealed class SyncSettings
{
    public int ShopifyPageSize { get; set; } = 250;
    public int MaxParallelism { get; set; } = 4;
    public int RequestsPerSecond { get; set; } = 4;
}
