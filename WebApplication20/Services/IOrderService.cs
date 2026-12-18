using Services.Models;

namespace ServiceDemo.Services
{
    public interface IOrderService
    {
        List<Order> GetAll();
        bool AddOrder(Order order);
    }
}