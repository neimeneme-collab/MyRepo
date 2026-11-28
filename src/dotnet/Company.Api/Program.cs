using Company.Application.Products;
using Company.Domain.Products;
using Company.Infrastructure.Products;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSingleton<IProductRepository, InMemoryProductRepository>();
builder.Services.AddScoped<ProductService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/products", async (ProductService service, CancellationToken ct) =>
        Results.Ok(await service.GetAllAsync(ct)))
    .Produces<IReadOnlyList<Product>>();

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
    })
    .Produces<Product>(StatusCodes.Status201Created)
    .Produces<string>(StatusCodes.Status400BadRequest);

app.Run();

public sealed record CreateProductRequest(string Name, decimal Price);
