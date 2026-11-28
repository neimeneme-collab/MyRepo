using Company.Domain.Products;

namespace Company.Application.Products;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Product product, CancellationToken ct = default);
}

public sealed class ProductService(IProductRepository repository)
{
    public Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default)
        => repository.GetAllAsync(ct);

    public async Task<Product> CreateAsync(string name, decimal price, CancellationToken ct = default)
    {
        var product = Product.Create(name, price);
        await repository.AddAsync(product, ct);
        return product;
    }
}
