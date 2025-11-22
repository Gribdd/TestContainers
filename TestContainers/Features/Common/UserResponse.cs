using Neo4j.Driver.Mapping;

namespace TestDriver.Features.Common;

public class UserResponse
{
    [MappingSource("u.id")]
    public string Id { get; set; } = null!;

    [MappingSource("u.name")]
    public string Name { get; set; } = null!;

    [MappingSource("u.email")]
    public string? Email { get; set; }
}
