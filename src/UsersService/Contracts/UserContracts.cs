namespace UsersService.Contracts;

public sealed record CreateUserRequest(string DisplayName);

public sealed record UserResponse(Guid UserId, string DisplayName);
