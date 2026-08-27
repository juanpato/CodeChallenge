using CodeChallenge.Interface;
using CodeChallenge.Models;

namespace CodeChallenge.Service
{
    public class ProductService : IProductService
    {
        private readonly IProductStore _store;

        public ProductService(IProductStore store)
        {
            _store = store;
        }

        public Task<IEnumerable<Product>> GetProductsAsync() => _store.GetAllAsync();

        public Task<Product?> GetProductByIdAsync(int id) => _store.GetByIdAsync(id);

        public Task<Product> AddProductAsync(ProductRequest request) =>
            _store.AddAsync(new Product
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                CreatedDate = DateTime.UtcNow
            });

        public async Task<(Product Product, bool Created)> UpsertProductAsync(int id, ProductRequest request)
        {
            var existing = await _store.GetByIdAsync(id);

            var product = new Product
            {
                Id = id,
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                // CreatedDate is stamped once, on creation, and survives every update.
                CreatedDate = existing?.CreatedDate ?? DateTime.UtcNow
            };

            var created = await _store.UpsertAsync(product);
            return (product, created);
        }

        public Task<bool> DeleteProductAsync(int id) => _store.RemoveAsync(id);
    }
}
