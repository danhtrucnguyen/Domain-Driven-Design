using DddEcomDemo.SharedKernel;
using DddEcomDemo.Catalog;

namespace DddEcomDemo.Sales;

// [DDD] Value Object
public readonly record struct ProductId(Guid Value);

// [DDD] Entity thuộc Aggregate Order
public sealed class OrderLine
{
    public ProductId ProductId { get; }
    public string ProductName { get; }
    public Money UnitPrice { get; }
    public int Quantity { get; private set; }
    public Money LineTotal => UnitPrice * Quantity;

    public OrderLine(ProductId productId, string productName, Money unitPrice, int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        ProductId = productId; ProductName = productName; UnitPrice = unitPrice; Quantity = quantity;
    }

    public void ChangeQuantity(int newQty)
    {
        if (newQty <= 0) throw new ArgumentOutOfRangeException(nameof(newQty));
        Quantity = newQty;
    }
}

// [DDD] Domain Event
public sealed class OrderPlacedEvent : IDomainEvent
{
    public Guid OrderId { get; }
    public Money Total { get; }
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public OrderPlacedEvent(Guid orderId, Money total) { OrderId = orderId; Total = total; }
}

// [DDD] Aggregate Root
public sealed class Order
{
    public Guid Id { get; }
    public Guid CustomerId { get; }
    private readonly List<OrderLine> _lines = new();
    public IReadOnlyCollection<OrderLine> Lines => _lines.AsReadOnly();
    public Money Total { get; private set; } = Money.Zero("VND");
    public bool IsPlaced { get; private set; }

    private readonly List<IDomainEvent> _pendingEvents = new();

    public Order(Guid id, Guid customerId)
    {
        Id = id; CustomerId = customerId;
    }

    public void AddItem(Product product, int qty)
    {
        if (IsPlaced) throw new InvalidOperationException("Order already placed.");
        var line = new OrderLine(new ProductId(product.Id), product.Name, product.Price, qty);
        _lines.Add(line);
        Recalculate();
    }

    public void AddDiscountLine(Money discount) // discount.Amount should be positive
    {
        if (discount.Amount <= 0) return;
        var negative = new Money(-discount.Amount, discount.Currency);
        var line = new OrderLine(new ProductId(Guid.NewGuid()), "Promotion Discount", negative, 1);
        _lines.Add(line);
        Recalculate();
    }

    public void Place()
    {
        if (!_lines.Any()) throw new InvalidOperationException("Order must have at least one item.");
        if (IsPlaced) throw new InvalidOperationException("Order already placed.");
        IsPlaced = true;
        _pendingEvents.Add(new OrderPlacedEvent(Id, Total));
    }

    private void Recalculate() => Total = _lines.Select(l => l.LineTotal)
        .Aggregate(Money.Zero("VND"), (a, b) => a + b);

    public IReadOnlyCollection<IDomainEvent> DequeueEvents()
    {
        var copy = _pendingEvents.ToList();
        _pendingEvents.Clear();
        return copy;
    }
}

// [DDD] Domain Service
public interface IPricingService
{
    Money ApplyPromotions(Money currentTotal);
}

public sealed class SimplePricingService : IPricingService
{
    public Money ApplyPromotions(Money currentTotal)
    {
        if (currentTotal.Currency != "VND") return currentTotal;
        return currentTotal.Amount > 1_500_000m
            ? new Money(currentTotal.Amount * 0.9m, currentTotal.Currency) // 10% off
            : currentTotal;
    }
}

// [Infra] Repo in-memory
public interface IOrderRepository
{
    Order? Get(Guid id);
    void Save(Order order);
}

public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly Dictionary<Guid, Order> _db = new();
    public Order? Get(Guid id) => _db.TryGetValue(id, out var o) ? o : null;
    public void Save(Order order) => _db[order.Id] = order;
}
