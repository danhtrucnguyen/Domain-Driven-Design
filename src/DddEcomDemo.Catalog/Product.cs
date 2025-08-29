using DddEcomDemo.SharedKernel;

namespace DddEcomDemo.Catalog;

// [DDD] Entity (Aggregate Root trong Catalog)
public sealed class Product
{
    public Guid Id { get; }
    public string Sku { get; }
    public string Name { get; private set; }
    public Money Price { get; private set; }

    public Product(Guid id, string sku, string name, Money price)
    {
        Id = id; Sku = sku; Name = name; Price = price;
    }

    public void Rename(string newName) => Name = newName;
    public void ChangePrice(Money newPrice) => Price = newPrice;
}

public interface IProductRepository
{
    Product? Get(Guid id);
    IReadOnlyCollection<Product> All();
}

// [Infra] In-memory repo for demo
public sealed class InMemoryProductRepository : IProductRepository
{
    private readonly Dictionary<Guid, Product> _db = new();

    public InMemoryProductRepository()
    {
        var p1 = new Product(Guid.NewGuid(), "SKU-TEE-001", "T-Shirt Basic", new Money(150_000, "VND"));
        var p2 = new Product(Guid.NewGuid(), "SKU-SNK-001", "Sneaker Alpha", new Money(1_200_000, "VND"));
        var p3 = new Product(Guid.NewGuid(), "SKU-BAG-001", "Crossbody Bag", new Money(450_000, "VND"));
        foreach (var p in new[] { p1, p2, p3 }) _db[p.Id] = p;
    }

    public Product? Get(Guid id) => _db.TryGetValue(id, out var p) ? p : null;
    public IReadOnlyCollection<Product> All() => _db.Values.ToList().AsReadOnly();
}
