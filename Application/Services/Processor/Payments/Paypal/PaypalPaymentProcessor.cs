using ProvaPub.Domain.Interfaces.Processor.Payments;

namespace ProvaPub.Application.Services.Processor.Payments.Paypal
{
    public class PaypalPaymentProcessor : IPaymentProcessor
    {
        public string Method => "paypal";

        public async Task<bool> ProcessPaymentAsync(decimal amount, int customerId)
        {
            await Task.Delay(50);

            return true;
        }
    }
}
