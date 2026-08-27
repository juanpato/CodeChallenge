using CodeChallenge.Controllers;
using CodeChallenge.Data;
using CodeChallenge.Models;
using CodeChallenge.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace CodeChallenge.Tests
{
    public class ProductControllerTests
    {
        private static ProductController CreateController() =>
            new(new ProductService(new InMemoryProductStore()));

        private static ProductRequest Request(string name = "Keyboard") =>
            new() { Name = name, Description = "Mechanical", Price = 129.99m };

        [Fact]
        public async Task AddProduct_Returns201WithALocationHeader()
        {
            var controller = CreateController();

            var result = await controller.AddProduct(Request());

            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(ProductController.GetProductById), created.ActionName);
            Assert.Equal(StatusCodes.Status201Created, created.StatusCode);
        }

        [Fact]
        public async Task UpsertProduct_Returns200WhenUpdating_And201WhenCreating()
        {
            var controller = CreateController();

            Assert.IsType<OkObjectResult>((await controller.UpsertProduct(1, Request())).Result);
            Assert.IsType<CreatedAtActionResult>((await controller.UpsertProduct(99, Request())).Result);
        }

        [Fact]
        public async Task GetProductById_Returns404ForAnUnknownId()
        {
            var controller = CreateController();

            Assert.IsType<NotFoundResult>((await controller.GetProductById(999)).Result);
        }

        [Fact]
        public async Task DeleteProduct_Returns204OnSuccess_Then404OnTheSecondCall()
        {
            var controller = CreateController();

            Assert.IsType<NoContentResult>(await controller.DeleteProduct(1));
            Assert.IsType<NotFoundResult>(await controller.DeleteProduct(1));
        }
    }
}
