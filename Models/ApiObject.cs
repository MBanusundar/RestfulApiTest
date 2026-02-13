namespace RestfulApiTests.Models;

public class ApiObject
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public ObjectData? Data { get; set; }
}

public class ObjectData
{
    public string? Color { get; set; }
    public string? Capacity { get; set; }
}
