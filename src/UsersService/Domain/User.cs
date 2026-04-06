namespace UsersService.Domain;

public sealed class User
{
    public Guid UserId { get; }
    public string DisplayName { get; }

    public User(Guid userId, string displayName)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User id cannot be empty.", nameof(userId));

        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException("Display name cannot be empty.", nameof(displayName));

        UserId = userId;
        DisplayName = displayName.Trim();
    }
}
