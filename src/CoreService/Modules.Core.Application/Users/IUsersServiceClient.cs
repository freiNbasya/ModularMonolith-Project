namespace Modules.Core.Application.Users;

public interface IUsersServiceClient
{
    Task EnsureUserExistsAsync(Guid userId, CancellationToken cancellationToken = default);
}
