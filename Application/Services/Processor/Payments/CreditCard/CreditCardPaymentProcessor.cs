using ProvaPub.Domain.Interfaces.Processor.Payments;

namespace ProvaPub.Application.Services.Processor.Payments.CreditCard
{
    public class CreditCardPaymentProcessor : IPaymentProcessor
    {
        public string Method => "creditcard";

        public async Task<bool> ProcessPaymentAsync(decimal amount, int customerId)
        {
            await Task.Delay(50);

            return true;
        }
    }
}
