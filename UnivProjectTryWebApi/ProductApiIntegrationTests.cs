using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using UnivProjectTryWebApi.Controllers;

public class ProductApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ProductApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateProduct_ReturnsCreatedProduct()
    {
        // Arrange
        var newProduct = new Product { Name = "Tablet", Description = "A tablet device", Price = 300m };
        var content = new StringContent(JsonConvert.SerializeObject(newProduct), Encoding.UTF8, "application/json");

        // Act  (match your route: /api/product if you used [Route("api/[controller]")] on ProductController)
        var response = await _client.PostAsync("/api/product", content);

        // Assert
        response.EnsureSuccessStatusCode();
        var responseBody = await response.Content.ReadAsStringAsync();
        var createdProduct = JsonConvert.DeserializeObject<Product>(responseBody);
        Assert.Equal("Tablet", createdProduct.Name);
    }
}
