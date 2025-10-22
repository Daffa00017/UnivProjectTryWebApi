using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using UnivProjectTryWebApi.Controllers;
using UnivProjectTryWebApi.Data;

public class ProductControllerTests
{
    private readonly ProductController _controller;
    private readonly Mock<AppDbContext> _contextMock;

    public ProductControllerTests()
    {
        _contextMock = new Mock<AppDbContext>();
        _controller = new ProductController(_contextMock.Object);
    }

    [Fact]
    public async Task GetAllProducts_ReturnsProducts()
    {
        // Arrange (your existing arrange code)

        // Act
        var action = _controller.GetAllProducts();          
        var ok = Assert.IsType<OkObjectResult>(action.Result);
        var result = Assert.IsAssignableFrom<IEnumerable<Product>>(ok.Value);

        // Assert
        Assert.Equal(2, result.Count());
        Assert.Equal("Laptop", result.First().Name);
    }
}
