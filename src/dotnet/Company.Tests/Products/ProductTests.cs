using Company.Application.Products;
using Company.Domain.Products;

namespace Company.Tests.Products;

public class ProductTests
{
    [Fact]
    public void Create_WithEmptyName_Throws()
        => Assert.Throws<ArgumentException>(() => Product.Create("  ", 10m));

    [Fact]
    public void Create_WithNegativePrice_Throws()
        => Assert.Throws<ArgumentException>(() => Product.Create("Tea", -1m));

    [Fact]
    public async Task Service_CreatesAndReturnsProduct()
    {
        var service = new ProductService(new FakeRepository());

        var product = await service.CreateAsync("Tea", 100m);

        Assert.Single(await service.GetAllAsync());
        Assert.Equal("Tea", product.Name);
    }

    private sealed class FakeRepository : IProductRepository
    {
        private readonly List<Product> _items = [];
        public Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Product>>(_items);
        public Task AddAsync(Product product, CancellationToken ct = default)
        {
            _items.Add(product);
            return Task.CompletedTask;
        }
    }
}
