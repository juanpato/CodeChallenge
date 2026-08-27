using CodeChallenge.Data;
using CodeChallenge.Models;
using CodeChallenge.Service;
using Xunit;

namespace CodeChallenge.Tests
{
    public class ProductServiceTests
    {
        private static ProductService CreateService() => new(new InMemoryProductStore());

        private static ProductRequest Request(string name = "Keyboard", decimal price = 129.99m) =>
            new() { Name = name, Description = "Mechanical", Price = price };

        [Fact]
        public async Task AddProduct_AssignsAnId_AndIsVisibleToLaterReads()
        {
            var service = CreateService();

            var created = await service.AddProductAsync(Request());

            Assert.True(created.Id > 0);
            Assert.Equal(created.Name, (await service.GetProductByIdAsync(created.Id))?.Name);
            Assert.Contains(await service.GetProductsAsync(), p => p.Id == created.Id);
        }

        [Fact]
        public async Task UpsertProduct_OnExistingId_ActuallyChangesTheStoredValues()
        {
            var service = CreateService();

            var (product, created) = await service.UpsertProductAsync(1, Request("Renamed", 10.5m));

            Assert.False(created);
            Assert.Equal(1, product.Id);

            var reloaded = await service.GetProductByIdAsync(1);
            Assert.Equal("Renamed", reloaded?.Name);
            Assert.Equal(10.5m, reloaded?.Price);
        }

        [Fact]
        public async Task UpsertProduct_KeepsTheOriginalCreatedDate()
        {
            var service = CreateService();
            var original = await service.GetProductByIdAsync(1);

            await service.UpsertProductAsync(1, Request("Renamed"));

            var reloaded = await service.GetProductByIdAsync(1);
            Assert.Equal(original?.CreatedDate, reloaded?.CreatedDate);
        }

        [Fact]
        public async Task UpsertProduct_OnUnknownId_CreatesIt()
        {
            var service = CreateService();

            var (product, created) = await service.UpsertProductAsync(99, Request());

            Assert.True(created);
            Assert.NotNull(await service.GetProductByIdAsync(99));
        }

        [Fact]
        public async Task UpsertProduct_OnUnknownId_DoesNotLetALaterAddReuseThatId()
        {
            var service = CreateService();
            await service.UpsertProductAsync(99, Request("Created through PUT"));

            var added = await service.AddProductAsync(Request("Added afterwards"));

            Assert.True(added.Id > 99);
            Assert.Equal("Created through PUT", (await service.GetProductByIdAsync(99))?.Name);
        }

        [Fact]
        public async Task DeleteProduct_ReportsSuccess_AndRemovesTheProduct()
        {
            var service = CreateService();

            Assert.True(await service.DeleteProductAsync(1));
            Assert.Null(await service.GetProductByIdAsync(1));
        }

        [Fact]
        public async Task DeleteProduct_OnUnknownId_ReportsFailure()
        {
            var service = CreateService();

            Assert.False(await service.DeleteProductAsync(999));
        }
    }
}
