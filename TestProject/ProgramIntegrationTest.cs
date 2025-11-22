using Microsoft.Extensions.DependencyInjection;
using Neo4j.Driver;
using TestDriver.Features.User;

namespace TestProject;

public class ProgramIntegrationTest(TestApiFactory webApplicationFactory) : IClassFixture<TestApiFactory>
{
    [Fact]
    public async Task Resolve_IAsyncSession_From_Program()
    {
        await using var scope = webApplicationFactory.Services.CreateAsyncScope();
        var session = scope.ServiceProvider.GetRequiredService<IAsyncSession>();
        await using (session)
        {
            var result = await session.RunAsync("CALL dbms.components() YIELD edition RETURN edition");
            var records = await result.ToListAsync();
            Assert.NotNull(records);
        }
    }

    [Fact]
    public async Task User_Should_Not_Be_Null()
    {
        var request = new CreateUser.Request("Allen", "test@example.com", "123");
        await using var scope = webApplicationFactory.Services.CreateAsyncScope();
        var session = scope.ServiceProvider.GetRequiredService<IAsyncSession>();
        await using (session)
        {
            var createUser = new CreateUser(session);
            var response = await createUser.Handle(
                request);

            Assert.NotNull(response);
            Assert.Equal(request.Name, response.Name);
            Assert.Equal(request.Email, response.Email);
        }
    }

    [Fact]
    public async Task UserHandler_Should_Throw_Exception()
    {
        var request = new CreateUser.Request("", "invalid-email", "123");
        await using var scope = webApplicationFactory.Services.CreateAsyncScope();
        var session = scope.ServiceProvider.GetRequiredService<IAsyncSession>();
        await using (session)
        {
            var createUser = new CreateUser(session);
            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await createUser.Handle(request);
            });
        }
    }
}
