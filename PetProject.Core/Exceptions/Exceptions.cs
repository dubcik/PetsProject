
using PetsProject.Exceptions;

namespace PetsProject.Core.Exceptions
{
    public class NotFoundException : AppException
    {
        public override int StatusCode => 404;
        public NotFoundException(string entityName, object key)
            : base($"{entityName} with key '{key}' was not found.")
        {
        }
    }
    public class CannotCreateException : AppException
    {
        public override int StatusCode => 400;
        public CannotCreateException(string entityName, string reason = "")
            : base($"Can't create {entityName}. {reason}")
        {
        }
    }

    public class CannotUpdateException : AppException
    {
        public override int StatusCode => 400;
        public CannotUpdateException(string entityName, string reason = "")
            : base($"Can't update {entityName}. {reason}")
        {
        }
    }

    public class CannotDeleteException : AppException
    {
        public override int StatusCode => 400;
        public CannotDeleteException(string entityName, string reason = "")
            : base($"Can't delete {entityName}. {reason}")
        {
        }
    }

    public class ValidationException : AppException
    {
        public override int StatusCode => 400;
        public ValidationException(string message)
            : base(message)
        {
        }
    }
}
