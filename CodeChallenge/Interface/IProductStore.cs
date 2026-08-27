using CodeChallenge.Models;

namespace CodeChallenge.Interface
{
    /// <summary>
    /// Storage abstraction. In-memory today; moving to EF Core means a new
    /// implementation, not a change to IProductService or the controller.
    /// </summary>
    public interface IProductStore
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);

        /// <summary>Assigns the Id and returns the stored product.</summary>
        Task<Product> AddAsync(Product product);

        /// <summary>Returns true when the product did not exist and was created.</summary>
        Task<bool> UpsertAsync(Product product);

        /// <summary>Returns true when a product was actually removed.</summary>
        Task<bool> RemoveAsync(int id);
    }
}
