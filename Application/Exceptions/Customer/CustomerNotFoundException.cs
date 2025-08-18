namespace ProvaPub.Application.Exceptions.Customer
{
    public class CustomerNotFoundException : CustomerException
    {
        public CustomerNotFoundException(string message) 
            : base(message) { }

        public CustomerNotFoundException(string message, Exception inner) 
            : base(message, inner) { }
    }
}
