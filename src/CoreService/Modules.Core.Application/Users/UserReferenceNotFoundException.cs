namespace Modules.Core.Application.Users;

public sealed class UserReferenceNotFoundException : Exception
{
    public UserReferenceNotFoundException()
        : base("Referenced user does not exist.")
    {
    }
}
