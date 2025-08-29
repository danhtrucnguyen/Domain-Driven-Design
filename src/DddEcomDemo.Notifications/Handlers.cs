using DddEcomDemo.Sales;

namespace DddEcomDemo.Notifications;

// [DDD] Bounded Context: Notifications - subscribe domain events
public static class Handlers
{
    public static Task OnOrderPlaced(OrderPlacedEvent e)
    {
        Console.WriteLine($"[Notifications] Order {e.OrderId} placed. Total = {e.Total}");
        return Task.CompletedTask;
    }
}
