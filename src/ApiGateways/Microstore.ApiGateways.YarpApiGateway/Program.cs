using Microsoft.AspNetCore.RateLimiting;
using Microstore.ApiGateways.YarpApiGateway;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddServiceDiscovery();

// Add services to the container
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddServiceDiscoveryDestinationResolver()
    .AddOpenApiForYarp()
    .AddDocumentTransformer<GatewayServerTransformer>();

builder.Services.AddRateLimiter(rateLimiterOptions =>
{
    rateLimiterOptions.AddFixedWindowLimiter("fixed", options =>
    {
        options.Window = TimeSpan.FromSeconds(10);
        options.PermitLimit = 5;
    });
});

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline
app.UseRateLimiter();
app.MapReverseProxy();
app.MapOpenApiForYarp();
app.MapScalarForYarp();
app.MapSwaggerUIForYarp();

app.Run();

