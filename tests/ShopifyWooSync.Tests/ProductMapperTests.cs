using ShopifyWooSync.Models.ShopifyModels;
using ShopifyWooSync.Services;

namespace ShopifyWooSync.Tests;

public class ProductMapperTests
{
    [Fact]
    public void ProductImportMapping_Should_Map_Product_Images_And_Attributes()
    {
        var mapper = new ProductMapper();
        var product = new ShopifyProduct
        {
            Title = "T-Shirt",
            BodyHtml = "<p>Soft cotton</p>",
            Handle = "tshirt",
            Options = [new ShopifyOption { Name = "Size", Values = ["S", "M"] }],
            Variants = [new ShopifyVariant { Sku = "TS-001", Price = "20", CompareAtPrice = "25", Grams = 200 }],
            Images = [new ShopifyImage { Src = "https://cdn.test/img.jpg" }]
        };

        var mapped = mapper.MapProduct(product, 7);

        Assert.Equal("T-Shirt", mapped.Name);
        Assert.Single(mapped.Images);
        Assert.Single(mapped.Attributes);
        Assert.Equal("TS-001", mapped.Sku);
    }

    [Fact]
    public void VariantImportMapping_Should_Map_Attributes_Price_Sku()
    {
        var mapper = new ProductMapper();
        var product = new ShopifyProduct
        {
            Options = [new ShopifyOption { Name = "Size", Values = ["S", "M"] }],
            Variants = [new ShopifyVariant { Id = 1, Sku = "SKU-1", Price = "9.9", Option1 = "S" }]
        };

        var variations = mapper.MapVariants(product);

        Assert.Single(variations);
        Assert.Equal("SKU-1", variations[0].Sku);
        Assert.Equal("9.9", variations[0].RegularPrice);
        Assert.Single(variations[0].Attributes);
    }

    [Fact]
    public void NullSafety_Should_Not_Throw_On_Empty_Product()
    {
        var mapper = new ProductMapper();
        var product = new ShopifyProduct();

        var mapped = mapper.MapProduct(product, 0);
        var variations = mapper.MapVariants(product);

        Assert.NotNull(mapped);
        Assert.NotNull(variations);
        Assert.Empty(variations);
        Assert.Equal(string.Empty, mapped.Name);
    }
}
