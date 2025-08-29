using DddEcomDemo.Catalog;
using DddEcomDemo.Notifications;
using DddEcomDemo.Sales;
using DddEcomDemo.SharedKernel;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// DI registrations
builder.Services.AddSingleton<IProductRepository, InMemoryProductRepository>();
builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
builder.Services.AddSingleton<IPricingService, SimplePricingService>();

// Register domain event handlers
DomainEvents.Register<OrderPlacedEvent>(Handlers.OnOrderPlaced);

var app = builder.Build();
app.MapControllers();

app.Run();
