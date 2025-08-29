using DddEcomDemo.Catalog;
using DddEcomDemo.Sales;
using DddEcomDemo.SharedKernel;
using Microsoft.AspNetCore.Mvc;

namespace DddEcomDemo.Api.Controllers;

public sealed record CreateOrderItem(Guid ProductId, int Quantity);
public sealed record CreateOrderRequest(Guid CustomerId, List<CreateOrderItem> Items);

[ApiController]
[Route("api/[controller]")]
public sealed class OrdersController : ControllerBase
{
    private readonly IProductRepository _productRepo;
    private readonly IOrderRepository _orderRepo;
    private readonly IPricingService _pricing;

    public OrdersController(IProductRepository productRepo, IOrderRepository orderRepo, IPricingService pricing)
    {
        _productRepo = productRepo; _orderRepo = orderRepo; _pricing = pricing;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest req)
    {
        var order = new Order(Guid.NewGuid(), req.CustomerId);

        foreach (var i in req.Items)
        {
            var p = _productRepo.Get(i.ProductId) ?? throw new ArgumentException($"Product not found: {i.ProductId}");
            order.AddItem(p, i.Quantity);
        }

        // Apply promotions
        var discountedTotal = _pricing.ApplyPromotions(order.Total);
        if (discountedTotal.Amount < order.Total.Amount)
        {
            var diff = new Money(order.Total.Amount - discountedTotal.Amount, discountedTotal.Currency);
            order.AddDiscountLine(diff);
        }

        order.Place();
        _orderRepo.Save(order);

        foreach (var e in order.DequeueEvents())
            await DomainEvents.Dispatch(e);

        return CreatedAtAction(nameof(GetById), new { id = order.Id }, new { order.Id });
    }

    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        var o = _orderRepo.Get(id);
        if (o is null) return NotFound();

        return Ok(new
        {
            o.Id,
            o.CustomerId,
            o.IsPlaced,
            Lines = o.Lines.Select(l => new
            {
                ProductId = l.ProductId.Value,
                l.ProductName,
                UnitPrice = l.UnitPrice.ToString(),
                l.Quantity,
                LineTotal = l.LineTotal.ToString()
            }),
            Total = o.Total.ToString()
        });
    }
}

/*
 GET http://localhost:5179/api/catalog
{
  "customerId": "11111111-1111-1111-1111-111111111111",
  "items": [
    { "productId": "id product", "quantity": 1 }
  ]
}
GET http://localhost:5179/api/orders/{id}
*/
