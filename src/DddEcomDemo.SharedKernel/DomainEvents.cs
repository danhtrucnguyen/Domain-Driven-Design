namespace DddEcomDemo.SharedKernel;

// [DDD] Domain Event contracts + simple in-memory dispatcher (bus)
public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}

public static class DomainEvents
{
    private static readonly Dictionary<Type, List<Func<IDomainEvent, Task>>> _handlers = new();

    public static void Register<T>(Func<T, Task> handler) where T : IDomainEvent
    {
        var t = typeof(T);
        if (!_handlers.ContainsKey(t)) _handlers[t] = new();
        _handlers[t].Add(e => handler((T)e));
    }

    public static Task Dispatch(IDomainEvent e)
    {
        if (_handlers.TryGetValue(e.GetType(), out var list))
            return Task.WhenAll(list.Select(h => h(e)));
        return Task.CompletedTask;
    }
}
