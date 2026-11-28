using Company.Application.Products;
using Company.Infrastructure.Products;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IProductRepository, InMemoryProductRepository>();
builder.Services.AddScoped<ProductService>();

var app = builder.Build();

app.MapGet("/products", async (ProductService service, CancellationToken ct) =>
    Results.Ok(await service.GetAllAsync(ct)));

app.MapPost("/products", async (CreateProductRequest request, ProductService service, CancellationToken ct) =>
{
    try
    {
        var product = await service.CreateAsync(request.Name, request.Price, ct);
        return Results.Created($"/products/{product.Id}", product);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(ex.Message);
    }
});

app.Run();

public sealed record CreateProductRequest(string Name, decimal Price);
