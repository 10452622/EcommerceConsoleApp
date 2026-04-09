using EcommerceConsoleApp.Models;

namespace EcommerceConsoleApp.Services
{
    public class OrderService
    {
        private readonly List<Order> _orders = new List<Order>();
        public void PlaceOrder(Order order)
        {
            _orders.Add(order);
            Console.WriteLine($"Order placed successfully! Total:{ order.Total:C} ");
        }
        public IEnumerable<Order> GetAllOrders() => _orders;
    }
}
