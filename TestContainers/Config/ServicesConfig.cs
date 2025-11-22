using Neo4j.Driver;

namespace TestDriver.Config;

public static class ServicesConfig
{
    public static WebApplicationBuilder AddNeo4J(this WebApplicationBuilder builder)
    {
        var neo4J = builder.Configuration.GetSection("neo4j").Get<Neo4jConfig>()!;

        builder.Services.AddSingleton(GraphDatabase.Driver(neo4J.Uri,
            AuthTokens.Basic(neo4J.Username, neo4J.Password)));

        builder.Services.AddTransient(sp => sp.GetRequiredService<IDriver>().AsyncSession());
        return builder;
    }

    public static WebApplicationBuilder AddConfig(this WebApplicationBuilder builder)
    {
        builder.Configuration
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables();
        return builder;
    }
}
