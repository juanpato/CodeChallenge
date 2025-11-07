using CodeChallenge.Models;

namespace CodeChallenge.Interface
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetProducts(List<Product> _dbContext);
        Task<Product> GetProductById(int id, List<Product> _dbContext);
        Task<Product> AddProduct(Product product, List<Product> _dbContext);
        Task<Product> UpdateProduct(Product product, List<Product> _dbContext);
        Task<Product> DeleteProduct(int id, List<Product> _dbContext);
    }
}
