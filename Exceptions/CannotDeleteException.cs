

namespace ProfixApi.Exceptions;

public class CannotDeleteException : Exception
{
    public CannotDeleteException(string message) : base(message) { }
}
