namespace ProvaPub.Application.Exceptions
{
    public class ApplicationServiceException : Exception
    {
        public ApplicationServiceException(string message) 
            : base(message) { }

        public ApplicationServiceException(string message, Exception inner) 
            : base(message, inner) { }
    }
}