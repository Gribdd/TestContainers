using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Neo4j.Driver;
using Testcontainers.Neo4j;

namespace TestProject;

public class TestApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly Neo4jContainer _container = new Neo4jBuilder().Build();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
    }

    public new async Task DisposeAsync()
    {
        await _container.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove existing Neo4j driver registration from Program class of the main project
            var descriptor = services.Single(
                d => d.ServiceType == typeof(IDriver));
            services.Remove(descriptor);

            // Register driver using testcontainer neo4j connection 
            services.AddSingleton<IDriver>(_ =>
                GraphDatabase.Driver(_container.GetConnectionString()));
        });
    }
}