using MessagesApi.Models;

namespace MessagesApi.Services;

public class OrderStore
{
    private readonly List<Order> _orders = new();
    private readonly object _lock = new();
    private int _nextId = 1;

    public List<Order> GetAll()
    {
        lock (_lock)
        {
            return _orders.ToList();
        }
    }

    public Order? GetById(int id)
    {
        lock (_lock)
        {
            return _orders.FirstOrDefault(o => o.Id == id);
        }
    }

    public Order Add(Order order)
    {
        lock (_lock)
        {
            order.Id = _nextId++;
            order.CreatedAt = DateTime.UtcNow;
            order.IsCompleted = false;
            _orders.Add(order);
            return order;
        }
    }
}
