using System.Text.Json.Serialization;

namespace ShopifyWooSync.Models.ShopifyModels;

public sealed class ShopifyProductsResponse
{
    [JsonPropertyName("products")]
    public List<ShopifyProduct> Products { get; set; } = [];
}

public sealed class ShopifyCollectionsResponse
{
    [JsonPropertyName("custom_collections")]
    public List<ShopifyCollection> Collections { get; set; } = [];
}

public sealed class ShopifyProduct
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("body_html")]
    public string BodyHtml { get; set; } = string.Empty;

    [JsonPropertyName("handle")]
    public string Handle { get; set; } = string.Empty;

    [JsonPropertyName("vendor")]
    public string Vendor { get; set; } = string.Empty;

    [JsonPropertyName("product_type")]
    public string ProductType { get; set; } = string.Empty;

    [JsonPropertyName("tags")]
    public string Tags { get; set; } = string.Empty;

    [JsonPropertyName("options")]
    public List<ShopifyOption> Options { get; set; } = [];

    [JsonPropertyName("variants")]
    public List<ShopifyVariant> Variants { get; set; } = [];

    [JsonPropertyName("images")]
    public List<ShopifyImage> Images { get; set; } = [];
}

public sealed class ShopifyVariant
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("sku")]
    public string Sku { get; set; } = string.Empty;

    [JsonPropertyName("price")]
    public string Price { get; set; } = "0";

    [JsonPropertyName("compare_at_price")]
    public string CompareAtPrice { get; set; } = "0";

    [JsonPropertyName("grams")]
    public decimal Grams { get; set; }

    [JsonPropertyName("option1")]
    public string Option1 { get; set; } = string.Empty;

    [JsonPropertyName("option2")]
    public string Option2 { get; set; } = string.Empty;

    [JsonPropertyName("option3")]
    public string Option3 { get; set; } = string.Empty;
}

public sealed class ShopifyImage
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("src")]
    public string Src { get; set; } = string.Empty;

    [JsonPropertyName("width")]
    public int Width { get; set; }

    [JsonPropertyName("height")]
    public int Height { get; set; }

    [JsonPropertyName("variant_ids")]
    public List<long> VariantIds { get; set; } = [];
}

public sealed class ShopifyOption
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("values")]
    public List<string> Values { get; set; } = [];
}

public sealed class ShopifyCollection
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("handle")]
    public string Handle { get; set; } = string.Empty;
}
