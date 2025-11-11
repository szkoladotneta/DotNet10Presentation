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

// Add Scalar UI for API documentation
app.MapScalarApiReference();

// In-memory product storage for demo
var products = new List<ProductResponse>
{
    new (1, "Laptop", 1299.99m, "Electronics", DateTime.UtcNow.AddDays(-10)),
    new (2, "Desk Chair", 299.99m, "Furniture", DateTime.UtcNow.AddDays(-5)),
    new (3, "Coffee Mug", 12.99m, "Kitchen", DateTime.UtcNow.AddDays(-2))
};

// Minimal API endpoints demonstrating .NET 10 features
app.MapGet("/api/products", () => TypedResults.Ok(products))
    .WithName("GetAllProducts")
    .WithSummary("Get all products")
    .WithDescription("Returns a list of all available products")
    .WithTags("Products")
    .WithOpenApi();

app.Run();
