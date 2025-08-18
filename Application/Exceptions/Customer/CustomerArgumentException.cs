namespace ProvaPub.Application.Exceptions.Customer
{
    public class CustomerArgumentException : CustomerException
    {
        public CustomerArgumentException(string message) 
            : base(message) { }

        public CustomerArgumentException(string message, Exception inner) 
            : base(message, inner) { }
    }
}
