namespace ShopifyWooSync.Infrastructure;

public static class PaginationHelper
{
    public static int ClampPageSize(int pageSize) => Math.Clamp(pageSize, 1, 250);

    public static int CalculateRemaining(int totalFetched, int? maxProducts)
    {
        if (!maxProducts.HasValue)
        {
            return int.MaxValue;
        }

        return Math.Max(0, maxProducts.Value - totalFetched);
    }
}
