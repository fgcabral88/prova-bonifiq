using ProvaPub.Domain.Interfaces.Processor.Payments;

namespace ProvaPub.Application.Services.Processor.Payments.Pix
{
    public class PixPaymentProcessor : IPaymentProcessor
    {
        public string Method => "pix";

        public async Task<bool> ProcessPaymentAsync(decimal amount, int customerId)
        {
            await Task.Delay(50);

            return true;
        }
    }
}
