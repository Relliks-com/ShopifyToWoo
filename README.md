# ShopifyToWoo Sync API

Production-ready ASP.NET Core Web API service to import Shopify collections/products and create equivalent WooCommerce categories/products/variations.

## Architecture (Clean Architecture)

- **API Layer**: `Controllers/SyncController.cs`
- **Application Layer**: interfaces + orchestration (`Application/Interfaces`, `Application/Services/SyncOrchestrator.cs`)
- **Domain/Models**: Shopify, WooCommerce, and sync contracts (`Models/*`)
- **Infrastructure Layer**: retry policy, pagination helper, request throttling (`Infrastructure/*`)
- **External Integrations**: Shopify + WooCommerce services (`Services/ShopifyService.cs`, `Services/WooCommerceService.cs`)

## Workflow

1. Parse Shopify collection URL
2. Resolve collection by handle
3. Pull products with pagination (`limit <= 250`, page loop)
4. Map product fields/variants/images/options to WooCommerce schema
5. Create/resolve WooCommerce category
6. Create product (duplicate prevention by SKU)
7. Create variations
8. Return import summary

## Field Mapping

| Shopify | WooCommerce |
|---|---|
| `title` | `name` |
| `body_html` | `description` |
| `handle` | `slug` |
| `vendor` | product attribute candidate |
| `product_type`/collection | category |
| `images.src` | `images[].src` |
| `variants.price` | `regular_price` |
| `variants.compare_at_price` | `sale_price` |
| `variants.sku` | `sku` |
| `variants.grams` | `weight` |
| `options` | `attributes` |

## Reliability and Safety

- **Null safety** everywhere via safe navigation and defaults (`""`, `0`, `[]`).
- **Retry policy** for status codes `429`, `500`, `502`, `503` (+ transient HTTP failures).
- **Request throttling** with fixed-window rate limiter.
- **Parallel processing** in sync orchestrator with configurable max degree.
- **Validation**:
  - Shopify collection/product payloads
  - WooCommerce create responses
  - product required fields and variant attribute consistency

## API Endpoint

`POST /api/sync/collection`

```json
{
  "collectionUrl": "https://your-store.myshopify.com/collections/summer",
  "limit": 100
}
```

## Configuration

Set in `appsettings.json` under `ApiSettings`:

- `Shopify.Store`, `Shopify.AccessToken`, `Shopify.ApiVersion`
- `WooCommerce.BaseUrl`, `WooCommerce.ConsumerKey`, `WooCommerce.ConsumerSecret`
- `Sync.ShopifyPageSize`, `Sync.MaxParallelism`, `Sync.RequestsPerSecond`

## Micro-Task Execution Log

### Phase 1 — Project Setup
- [✔] Project created
- [✔] DI configured
- [✔] HttpClientFactory configured
- [✔] Packages installed in project file

### Phase 2 — Models
- [✔] ShopifyProduct model
- [✔] ShopifyVariant model
- [✔] ShopifyImage model
- [✔] WooProduct model
- [✔] WooVariation model

### Phase 3 — Shopify Integration
- [✔] ShopifyService created
- [✔] Authentication implemented
- [✔] Product retrieval implemented
- [✔] Pagination implemented

### Phase 4 — WooCommerce Integration
- [✔] WooCommerceService created
- [✔] Category creation working
- [✔] Product creation working
- [✔] Variation creation working
- [✔] SKU duplication prevention

### Phase 5 — Product Mapping
- [✔] Base mapping
- [✔] Image mapping
- [✔] Attribute mapping
- [✔] Variant mapping
- [✔] Null safety checks

### Phase 6 — Sync Controller
- [✔] Endpoint created
- [✔] Collection parsing working
- [✔] Products fetched
- [✔] Category created
- [✔] Products imported

### Validation Status
- [✔] Product mapping validated by unit tests
- [✔] Variant mapping validated by unit tests
- [✔] Category orchestration validated by unit tests
- [✔] Null safety validated by unit tests
