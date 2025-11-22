using Neo4j.Driver;
using Testcontainers.Neo4j;

namespace TestProject;

public abstract class BaseIntegration : IAsyncLifetime
{
    protected readonly Neo4jContainer _neo4jContainer;

    public abstract string Edition { get; }

    protected BaseIntegration(Neo4jContainer neo4JContainer)
    {
        _neo4jContainer = neo4JContainer;
    }

    public async Task DisposeAsync()
    {
        await DisposeAsyncCore()
            .ConfigureAwait(false);

        GC.SuppressFinalize(this);
    }

    public async Task InitializeAsync()
    {
        await _neo4jContainer.StartAsync()
            .ConfigureAwait(false);
    }

    protected virtual ValueTask DisposeAsyncCore()
    {
        return _neo4jContainer.DisposeAsync();
    }

    [Fact]
    public async Task SessionReturnsDatabase()
    {
        // Given
        const string neo4jDatabase = "neo4j";

        using var driver = GraphDatabase.Driver(_neo4jContainer.GetConnectionString());

        // When
        using var session = driver.AsyncSession(sessionConfigBuilder => sessionConfigBuilder.WithDatabase(neo4jDatabase));

        var result = await session.RunAsync("CALL dbms.components() YIELD edition RETURN edition")
            .ConfigureAwait(true);

        var record = await result.SingleAsync()
            .ConfigureAwait(true);

        var edition = record["edition"].As<string>();

        // Then
        Assert.Equal(neo4jDatabase, session.SessionConfig.Database);
        Assert.Equal(Edition, edition);
    }

    public sealed class Neo4jDefaultConfiguration : BaseIntegration
    {
        public Neo4jDefaultConfiguration()
            : base(new Neo4jBuilder().Build())
        {
        }

        public override string Edition => "community";
    }

}
