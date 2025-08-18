namespace ProvaPub.Application.Exceptions.Customer
{
    public class CustomerOperationException : CustomerException
    {
        public CustomerOperationException(string message) 
            : base(message) { }

        public CustomerOperationException(string message, Exception inner) 
            : base(message, inner) { }
    }
}
