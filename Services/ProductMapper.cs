using ShopifyWooSync.Application.Interfaces;
using ShopifyWooSync.Models.ShopifyModels;
using ShopifyWooSync.Models.WooModels;

namespace ShopifyWooSync.Services;

public sealed class ProductMapper : IProductMapper
{
    public WooProductRequest MapProduct(ShopifyProduct product, long categoryId)
    {
        var defaultVariant = product?.Variants?.FirstOrDefault();

        var attributes = (product?.Options ?? [])
            .Where(o => !string.IsNullOrWhiteSpace(o?.Name))
            .Select(o => new WooAttribute
            {
                Name = o?.Name ?? string.Empty,
                Visible = true,
                Variation = true,
                Options = o?.Values?.Where(v => !string.IsNullOrWhiteSpace(v)).Distinct().ToList() ?? []
            })
            .Where(a => a.Options.Count > 0)
            .ToList();

        var images = (product?.Images ?? [])
            .Where(i => !string.IsNullOrWhiteSpace(i?.Src))
            .Select(i => new WooImage { Src = i?.Src ?? string.Empty })
            .ToList();

        return new WooProductRequest
        {
            Name = product?.Title ?? string.Empty,
            Description = product?.BodyHtml ?? string.Empty,
            Slug = product?.Handle ?? string.Empty,
            Sku = defaultVariant?.Sku ?? string.Empty,
            RegularPrice = defaultVariant?.Price ?? "0",
            SalePrice = defaultVariant?.CompareAtPrice ?? string.Empty,
            Weight = (defaultVariant?.Grams ?? 0).ToString("0.##"),
            Categories = categoryId > 0 ? [new WooCategoryRef { Id = categoryId }] : [],
            Images = images,
            Attributes = attributes
        };
    }

    public IReadOnlyList<WooVariationRequest> MapVariants(ShopifyProduct product)
    {
        var variants = product?.Variants ?? [];
        var options = product?.Options ?? [];

        return variants.Select(v =>
        {
            var attrs = new List<WooVariationAttribute>();
            var values = new[] { v?.Option1 ?? string.Empty, v?.Option2 ?? string.Empty, v?.Option3 ?? string.Empty };

            for (var i = 0; i < options.Count && i < values.Length; i++)
            {
                var optionName = options[i]?.Name ?? string.Empty;
                var optionValue = values[i] ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(optionName) && !string.IsNullOrWhiteSpace(optionValue))
                {
                    attrs.Add(new WooVariationAttribute
                    {
                        Name = optionName,
                        Option = optionValue
                    });
                }
            }

            var variantImage = (product?.Images ?? []).FirstOrDefault(i => (i?.VariantIds ?? []).Contains(v?.Id ?? 0));

            return new WooVariationRequest
            {
                Sku = v?.Sku ?? string.Empty,
                RegularPrice = v?.Price ?? "0",
                SalePrice = v?.CompareAtPrice ?? string.Empty,
                Weight = (v?.Grams ?? 0).ToString("0.##"),
                Attributes = attrs,
                Image = !string.IsNullOrWhiteSpace(variantImage?.Src)
                    ? new WooImage { Src = variantImage?.Src ?? string.Empty }
                    : null
            };
        }).ToList();
    }
}
