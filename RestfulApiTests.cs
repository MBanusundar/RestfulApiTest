using System.Net;
using System.Text;
using Newtonsoft.Json;
using RestfulApiTests.Models;

namespace RestfulApiTests;

public class RestfulApiTests : IDisposable
{
    private readonly HttpClient _client;
    private const string BaseUrl = "https://api.restful-api.dev/objects";
    private string? _createdObjectId;

    public RestfulApiTests()
    {
        _client = new HttpClient();
    }

    [Fact]
    public async Task Test1_GetAllObjects_ReturnsSuccessAndList()
    {
        var response = await _client.GetAsync(BaseUrl);
        
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var content = await response.Content.ReadAsStringAsync();
        var objects = JsonConvert.DeserializeObject<List<ApiObject>>(content);
        
        Assert.NotNull(objects);
        Assert.NotEmpty(objects);
    }

    [Fact]
    public async Task Test2_CreateObject_ReturnsCreatedObject()
    {
        var newObject = new
        {
            name = "Test Device",
            data = new
            {
                color = "Blue",
                capacity = "256GB"
            }
        };

        var json = JsonConvert.SerializeObject(newObject);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await _client.PostAsync(BaseUrl, content);
        
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var createdObject = JsonConvert.DeserializeObject<ApiObject>(responseContent);
        
        Assert.NotNull(createdObject);
        Assert.NotNull(createdObject.Id);
        Assert.Equal("Test Device", createdObject.Name);
        Assert.Equal("Blue", createdObject.Data?.Color);
        Assert.Equal("256GB", createdObject.Data?.Capacity);
        
        _createdObjectId = createdObject.Id;
    }

    [Fact]
    public async Task Test3_GetSingleObject_ReturnsObject()
    {
        var newObject = new
        {
            name = "Single Test Device",
            data = new { color = "Red", capacity = "128GB" }
        };

        var json = JsonConvert.SerializeObject(newObject);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var createResponse = await _client.PostAsync(BaseUrl, content);
        var createdContent = await createResponse.Content.ReadAsStringAsync();
        var created = JsonConvert.DeserializeObject<ApiObject>(createdContent);
        
        var response = await _client.GetAsync($"{BaseUrl}/{created!.Id}");
        
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var retrievedObject = JsonConvert.DeserializeObject<ApiObject>(responseContent);
        
        Assert.NotNull(retrievedObject);
        Assert.Equal(created.Id, retrievedObject.Id);
        Assert.Equal("Single Test Device", retrievedObject.Name);
    }

    [Fact]
    public async Task Test4_UpdateObject_ReturnsUpdatedObject()
    {
        var newObject = new
        {
            name = "Update Test Device",
            data = new { color = "Green", capacity = "512GB" }
        };

        var json = JsonConvert.SerializeObject(newObject);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var createResponse = await _client.PostAsync(BaseUrl, content);
        var createdContent = await createResponse.Content.ReadAsStringAsync();
        var created = JsonConvert.DeserializeObject<ApiObject>(createdContent);

        var updatedObject = new
        {
            name = "Updated Device Name",
            data = new { color = "Yellow", capacity = "1TB" }
        };

        var updateJson = JsonConvert.SerializeObject(updatedObject);
        var updateContent = new StringContent(updateJson, Encoding.UTF8, "application/json");
        
        var response = await _client.PutAsync($"{BaseUrl}/{created!.Id}", updateContent);
        
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var updated = JsonConvert.DeserializeObject<ApiObject>(responseContent);
        
        Assert.NotNull(updated);
        Assert.Equal(created.Id, updated.Id);
        Assert.Equal("Updated Device Name", updated.Name);
        Assert.Equal("Yellow", updated.Data?.Color);
        Assert.Equal("1TB", updated.Data?.Capacity);
    }

    [Fact]
    public async Task Test5_DeleteObject_ReturnsSuccess()
    {
        var newObject = new
        {
            name = "Delete Test Device",
            data = new { color = "Black", capacity = "64GB" }
        };

        var json = JsonConvert.SerializeObject(newObject);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var createResponse = await _client.PostAsync(BaseUrl, content);
        var createdContent = await createResponse.Content.ReadAsStringAsync();
        var created = JsonConvert.DeserializeObject<ApiObject>(createdContent);

        var response = await _client.DeleteAsync($"{BaseUrl}/{created!.Id}");
        
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var getResponse = await _client.GetAsync($"{BaseUrl}/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Test6_PatchObject_ReturnsUpdatedObject()
    {
        var newObject = new
        {
            name = "Patch Test Device",
            data = new { color = "Purple", capacity = "256GB" }
        };

        var json = JsonConvert.SerializeObject(newObject);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var createResponse = await _client.PostAsync(BaseUrl, content);
        var createdContent = await createResponse.Content.ReadAsStringAsync();
        var created = JsonConvert.DeserializeObject<ApiObject>(createdContent);

        var patchObject = new { name = "Patched Device" };
        var patchJson = JsonConvert.SerializeObject(patchObject);
        var patchContent = new StringContent(patchJson, Encoding.UTF8, "application/json");
        
        var response = await _client.PatchAsync($"{BaseUrl}/{created!.Id}", patchContent);
        
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var patched = JsonConvert.DeserializeObject<ApiObject>(responseContent);
        
        Assert.NotNull(patched);
        Assert.Equal(created.Id, patched.Id);
        Assert.Equal("Patched Device", patched.Name);
    }

    [Fact]
    public async Task Test7_CreateObjectWithoutData_ReturnsCreatedObject()
    {
        var newObject = new { name = "Simple Device" };

        var json = JsonConvert.SerializeObject(newObject);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await _client.PostAsync(BaseUrl, content);
        
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var createdObject = JsonConvert.DeserializeObject<ApiObject>(responseContent);
        
        Assert.NotNull(createdObject);
        Assert.NotNull(createdObject.Id);
        Assert.Equal("Simple Device", createdObject.Name);
    }

    public void Dispose()
    {
        _client?.Dispose();
    }
}
