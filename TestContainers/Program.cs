using Neo4j.Driver;
using TestDriver.Config;
using TestDriver.Features.User;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder
    .AddConfig()
    .AddNeo4J();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
}

app.UseHttpsRedirection();

await using (var scope = app.Services.CreateAsyncScope())
{
    var session = scope.ServiceProvider.GetRequiredService<IAsyncSession>();
    await using (session)
    {
        var createUser = new CreateUser(session);
        var response = await createUser.Handle(
            new CreateUser.Request("Allen", "test@example.com", "123"));
        Console.WriteLine($"Created user: {response.Id} {response.Name} {response.Email}");
    }
}

app.Run();

public partial class Program { }
