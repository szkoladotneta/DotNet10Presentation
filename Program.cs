using DotNet10Presentation.Components;
using DotNet10Presentation.Services;
using DotNet10Presentation.Models;
using System.ComponentModel.DataAnnotations;
using Scalar.AspNetCore;
using Microsoft.AspNetCore.Http.HttpResults;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add custom services
builder.Services.AddScoped<CodeExecutionService>();
builder.Services.AddScoped<PlaygroundModalService>();

// Configure JSON serialization for OpenAPI 3.1 integer handling
builder.Services.ConfigureHttpJsonOptions(options =>
{
    // For proper type: integer in OpenAPI (not pattern-based strings)
    options.SerializerOptions.NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.Strict;
});

// Add OpenAPI with 3.1 support
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info.Title = ".NET 10 Demo API";
        document.Info.Version = "v1";
        document.Info.Description = "Sample Minimal API demonstrating .NET 10 features";
        return Task.CompletedTask;
    });
    options.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_1;
});

// Add OpenTelemetry with metrics export to Aspire Dashboard
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("DotNet10Presentation"))
    .WithMetrics(metrics =>
    {
        metrics
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddRuntimeInstrumentation()
            .AddOtlpExporter(options =>
            {
                // Aspire Dashboard default endpoint
                options.Endpoint = new Uri("http://localhost:4317");
            });
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Map OpenAPI endpoints
app.MapOpenApi();
app.MapOpenApi("/openapi/swagger.yaml");

// Add Scalar UI for API documentation
app.MapScalarApiReference();

// In-memory product storage for demo
var products = new List<ProductResponse>
{
    new (1, "Laptop", "High-performance gaming laptop", 1299.99m, 15, "Electronics", DateTime.UtcNow.AddDays(-10)),
    new (2, "Desk Chair", null, 299.99m, null, "Furniture", DateTime.UtcNow.AddDays(-5)),
    new (3, "Coffee Mug", "Ceramic mug with logo", 12.99m, 50, "Kitchen", DateTime.UtcNow.AddDays(-2))
};

// Minimal API endpoints demonstrating .NET 10 features
app.MapGet("/api/products", () => TypedResults.Ok(products))
    .WithName("GetAllProducts")
    .WithSummary("Get all products")
    .WithDescription("Returns a list of all available products")
    .WithTags("Products");

app.Run();
