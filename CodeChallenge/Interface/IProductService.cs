using CodeChallenge.Models;

namespace CodeChallenge.Interface
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetProductsAsync();
        Task<Product?> GetProductByIdAsync(int id);
        Task<Product> AddProductAsync(ProductRequest request);
        Task<(Product Product, bool Created)> UpsertProductAsync(int id, ProductRequest request);
        Task<bool> DeleteProductAsync(int id);
    }
}
