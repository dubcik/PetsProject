namespace PetsProject.Exceptions
{
    public abstract class AppException : Exception
    {
        public virtual int StatusCode { get; } = 500;

        protected AppException(string message)
            : base(message)
        {
        }

        protected AppException(string message, Exception? innerException)
            : base(message, innerException)
        {
        }
    }
}
