using ProvaPub.Domain.Models;
using ProvaPub.Infrastructure.Repository;
using ProvaPub.Domain.Interfaces.Processor.Payments;
using ProvaPub.Domain.Interfaces.Services.OrderService;

namespace ProvaPub.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly TestDbContext _ctx;
        private readonly IPaymentProcessor[] _processors;

        public OrderService(TestDbContext ctx, IEnumerable<IPaymentProcessor> processors)
        {
            _ctx = ctx;
            _processors = (processors ?? Array.Empty<IPaymentProcessor>()).ToArray();
        }

        public async Task<Order> PayOrderAsync(string paymentMethod, decimal paymentValue, int customerId)
        {
            var processor = _processors.FirstOrDefault(p => p.CanHandle(paymentMethod));

            if (processor is null)
                throw new InvalidOperationException($"Forma de pagamento '{paymentMethod}' não suportada.");

            var processed = await processor.ProcessPaymentAsync(paymentValue, customerId);

            if (!processed)
                throw new InvalidOperationException("Pagamento falhou.");

            var order = new Order
            {
                CustomerId = customerId,
                Value = paymentValue,
            };

            var saved = await InsertOrder(order);

            return saved;
        }

        public async Task<Order> InsertOrder(Order order)
        {
            if (order is null) 
                throw new ArgumentNullException(nameof(order));

            order.OrderDate = DateTime.UtcNow;

            var entry = await _ctx.Orders.AddAsync(order);

            await _ctx.SaveChangesAsync();

            return entry.Entity;
        }
    }
}

