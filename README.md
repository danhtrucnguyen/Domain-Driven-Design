# DddEcomDemo (.NET 8, DDD mini)

**Bounded Contexts**: Catalog, Sales/Ordering, Notifications, plus SharedKernel.
**Entities/VO/Aggregates/Domain Services/Events** are annotated in code.

## Run

### Option A: Visual Studio 2022
1. Open `DddEcomDemo.sln`
2. Set startup project to `DddEcomDemo.Api`
3. Run (F5). If port collision occurs, edit `src/DddEcomDemo.Api/Properties/launchSettings.json` (`applicationUrl`).

### Option B: CLI
```bash
dotnet build
dotnet run --project src/DddEcomDemo.Api/DddEcomDemo.Api.csproj
```

## Endpoints
- `GET  /api/info`
- `GET  /api/catalog`
- `POST /api/orders` body:
```json
{
  "customerId": "11111111-1111-1111-1111-111111111111",
  "items": [
    { "productId": "<COPY_ID_FROM_/api/catalog>", "quantity": 1 }
  ]
}
```
- `GET  /api/orders/{id}`

> Khi tạo đơn, **OrderPlacedEvent** được publish và **Notifications** in log trong console.

## Mapping DDD nhanh
- **Bounded Contexts**: `Catalog`, `Sales`, `Notifications` (+ `SharedKernel`).
- **Entities**: `Catalog.Product`, `Sales.OrderLine`.
- **Value Objects**: `SharedKernel.Money`, `Sales.ProductId`.
- **Aggregate Root**: `Sales.Order`.
- **Domain Service**: `Sales.IPricingService` (`SimplePricingService`).
- **Domain Events**: `Sales.OrderPlacedEvent` + `SharedKernel.DomainEvents`.
