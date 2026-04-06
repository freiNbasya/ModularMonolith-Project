namespace Modules.Core.Application.Users;

public sealed class UsersServiceUnavailableException : Exception
{
    public UsersServiceUnavailableException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
