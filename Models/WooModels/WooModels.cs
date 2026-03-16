using System.Text.Json.Serialization;

namespace ShopifyWooSync.Models.WooModels;

public sealed class WooProductRequest
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("slug")]
    public string Slug { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = "variable";

    [JsonPropertyName("sku")]
    public string Sku { get; set; } = string.Empty;

    [JsonPropertyName("regular_price")]
    public string RegularPrice { get; set; } = "0";

    [JsonPropertyName("sale_price")]
    public string SalePrice { get; set; } = string.Empty;

    [JsonPropertyName("weight")]
    public string Weight { get; set; } = "0";

    [JsonPropertyName("categories")]
    public List<WooCategoryRef> Categories { get; set; } = [];

    [JsonPropertyName("images")]
    public List<WooImage> Images { get; set; } = [];

    [JsonPropertyName("attributes")]
    public List<WooAttribute> Attributes { get; set; } = [];
}

public sealed class WooVariationRequest
{
    [JsonPropertyName("sku")]
    public string Sku { get; set; } = string.Empty;

    [JsonPropertyName("regular_price")]
    public string RegularPrice { get; set; } = "0";

    [JsonPropertyName("sale_price")]
    public string SalePrice { get; set; } = string.Empty;

    [JsonPropertyName("weight")]
    public string Weight { get; set; } = "0";

    [JsonPropertyName("attributes")]
    public List<WooVariationAttribute> Attributes { get; set; } = [];

    [JsonPropertyName("image")]
    public WooImage? Image { get; set; }
}

public sealed class WooCategoryRequest
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("slug")]
    public string Slug { get; set; } = string.Empty;
}

public sealed class WooProductResponse
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("sku")]
    public string Sku { get; set; } = string.Empty;
}

public sealed class WooCategoryResponse
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("slug")]
    public string Slug { get; set; } = string.Empty;
}

public sealed class WooCategoryRef
{
    [JsonPropertyName("id")]
    public long Id { get; set; }
}

public sealed class WooImage
{
    [JsonPropertyName("src")]
    public string Src { get; set; } = string.Empty;
}

public sealed class WooAttribute
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("visible")]
    public bool Visible { get; set; } = true;

    [JsonPropertyName("variation")]
    public bool Variation { get; set; } = true;

    [JsonPropertyName("options")]
    public List<string> Options { get; set; } = [];
}

public sealed class WooVariationAttribute
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("option")]
    public string Option { get; set; } = string.Empty;
}
