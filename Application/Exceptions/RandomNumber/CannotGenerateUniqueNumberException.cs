namespace ProvaPub.Application.Exceptions
{
    public class CannotGenerateUniqueNumberException : Exception
    {
        public CannotGenerateUniqueNumberException(string message) 
            : base(message) { }

        public CannotGenerateUniqueNumberException(string message, Exception inner) 
            : base(message, inner) { }
    }
}
