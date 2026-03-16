using System.Net.Http.Headers;
using System.Text;
using ShopifyWooSync.Application.Interfaces;
using ShopifyWooSync.Application.Services;
using ShopifyWooSync.Configuration;
using ShopifyWooSync.Infrastructure;
using ShopifyWooSync.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var apiSettings = new ApiSettings();
builder.Configuration.GetSection("ApiSettings").Bind(apiSettings);
builder.Services.AddSingleton(apiSettings);

builder.Services.AddSingleton(new RequestThrottler(apiSettings.Sync.RequestsPerSecond));

builder.Services.AddHttpClient<IShopifyService, ShopifyService>(client =>
{
    var baseUrl = $"https://{apiSettings.Shopify.Store}.myshopify.com/admin/api/{apiSettings.Shopify.ApiVersion}/";
    client.BaseAddress = new Uri(baseUrl);
}).AddPolicyHandler(RetryPolicy.CreateHttpRetryPolicy());

builder.Services.AddHttpClient<IWooCommerceService, WooCommerceService>(client =>
{
    var safeBaseUrl = apiSettings.WooCommerce.BaseUrl?.TrimEnd('/') ?? string.Empty;
    client.BaseAddress = new Uri($"{safeBaseUrl}/wp-json/wc/v3/");

    var token = Convert.ToBase64String(Encoding.ASCII.GetBytes(
        $"{apiSettings.WooCommerce.ConsumerKey}:{apiSettings.WooCommerce.ConsumerSecret}"));
    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", token);
}).AddPolicyHandler(RetryPolicy.CreateHttpRetryPolicy());

builder.Services.AddScoped<IProductMapper, ProductMapper>();
builder.Services.AddScoped<ISyncOrchestrator, SyncOrchestrator>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<VariantService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
