using System.Collections.Concurrent;
using Company.Application.Products;
using Company.Domain.Products;

namespace Company.Infrastructure.Products;

public sealed class InMemoryProductRepository : IProductRepository
{
    private readonly ConcurrentDictionary<Guid, Product> _items = new();

    public Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<Product>>(_items.Values.ToList());

    public Task AddAsync(Product product, CancellationToken ct = default)
    {
        _items[product.Id] = product;
        return Task.CompletedTask;
    }
}
