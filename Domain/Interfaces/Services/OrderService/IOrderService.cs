using ProvaPub.Domain.Models;

namespace ProvaPub.Domain.Interfaces.Services.OrderService
{
    public interface IOrderService
    {
        Task<Order> PayOrderAsync(string paymentMethod, decimal paymentValue, int customerId);
    }
}
