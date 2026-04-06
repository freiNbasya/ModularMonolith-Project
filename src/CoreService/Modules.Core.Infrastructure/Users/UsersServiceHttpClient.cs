using System.Net;
using Modules.Core.Application.Users;

namespace Modules.Core.Infrastructure.Users;

public sealed class UsersServiceHttpClient : IUsersServiceClient
{
    private readonly HttpClient _httpClient;

    public UsersServiceHttpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task EnsureUserExistsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.GetAsync(new Uri($"users/{userId}", UriKind.Relative), cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
                throw new UserReferenceNotFoundException();

            if (!response.IsSuccessStatusCode)
                throw new UsersServiceUnavailableException($"Users service returned {(int)response.StatusCode}.");
        }
        catch (UserReferenceNotFoundException)
        {
            throw;
        }
        catch (OperationCanceledException oce) when (oce.CancellationToken == cancellationToken)
        {
            throw;
        }
        catch (HttpRequestException ex)
        {
            throw new UsersServiceUnavailableException("Users service is unreachable.", ex);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException || !cancellationToken.IsCancellationRequested)
        {
            throw new UsersServiceUnavailableException("Users service request timed out.", ex);
        }
    }
}

public sealed class UsersServiceOptions
{
    public const string SectionName = "UsersService";

    public string BaseUrl { get; set; } = "http://localhost:8081";
}
