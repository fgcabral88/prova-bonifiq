namespace ProvaPub.Application.Exceptions.Customer
{
    public class CustomerException : ApplicationServiceException
    {
        public CustomerException(string message) 
            : base(message) { }

        public CustomerException(string message, Exception inner) 
            : base(message, inner) { }
    }
}
