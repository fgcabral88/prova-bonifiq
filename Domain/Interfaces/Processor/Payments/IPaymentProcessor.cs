namespace ProvaPub.Domain.Interfaces.Processor.Payments
{
    public interface IPaymentProcessor
    {
        string Method { get; }
        bool CanHandle(string method) => string.Equals(Method, method, StringComparison.OrdinalIgnoreCase);
        Task<bool> ProcessPaymentAsync(decimal amount, int customerId);
    }
}
