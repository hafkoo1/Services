using Services.Models;

namespace Services.Services
{
    public class OrderService : IOrderService
    {
        private readonly List<Order> _items = new()
        {
            new Order { Id = 1, Title = "Ноутбук", Price = 35000, Amount = 1, InStock = 5 },
            new Order { Id = 2, Title = "Мишка", Price = 750, Amount = 2, InStock = 10 },
            new Order { Id = 3, Title = "Клавіатура", Price = 2400, Amount = 1, InStock = 3 },
            new Order { Id = 4, Title = "Монітор", Price = 9800, Amount = 2, InStock = 4 },
            new Order { Id = 5, Title = "USB-хаб", Price = 450, Amount = 5, InStock = 12 }
        };

        public List<Order> GetAll() => _items;

        public bool AddOrder(Order order)
        {
            if (order.Amount > order.InStock) return false;

            order.InStock -= order.Amount;
            order.Id = _items.Any() ? _items.Max(x => x.Id) + 1 : 1;
            _items.Add(order);
            return true;
        }
    }
}