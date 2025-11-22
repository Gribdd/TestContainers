using Neo4j.Driver;
using Neo4j.Driver.Mapping;
using TestDriver.Features.Common;

namespace TestDriver.Features.User;


public class CreateUser(IAsyncSession session)
{
    public record Request(string Name, string Email, string Password);
    public async Task<UserResponse> Handle(Request request)
    {
        ValidateRequest(request);
        var query = @"
            CREATE (u:TestUser $props)
            RETURN u
        ";
        var parameters = new Dictionary<string, object>
        {
            { "name", request.Name },
            { "email", request.Email },
            { "password", request.Password },
            { "id", Guid.CreateVersion7().ToString() }
        };

        var result = await session.RunAsync(query, new { props = parameters });
        var record = await result.SingleAsync();
        return record.AsObject<UserResponse>();
    }

    private static void ValidateRequest(Request request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Name is required");
        if (string.IsNullOrWhiteSpace(request.Email))
            throw new ArgumentException("Email is required");
        if (string.IsNullOrWhiteSpace(request.Password))
            throw new ArgumentException("Password is required");
    }
}
