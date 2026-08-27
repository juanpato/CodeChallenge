using System.Collections.Concurrent;
using CodeChallenge.Interface;
using CodeChallenge.Models;

namespace CodeChallenge.Data
{
    /// <summary>
    /// Process-wide product store. Registered as a singleton so writes survive across
    /// requests, which means it is hit concurrently: hence ConcurrentDictionary and an
    /// interlocked Id sequence rather than a plain List.
    /// </summary>
    public class InMemoryProductStore : IProductStore
    {
        private readonly ConcurrentDictionary<int, Product> _products = new();
        private int _lastId;

        public InMemoryProductStore()
        {
            for (var i = 1; i <= 5; i++)
            {
                Insert(new Product
                {
                    Name = $"Test{i}",
                    Description = $"Test{i}",
                    Price = i,
                    CreatedDate = DateTime.UtcNow
                });
            }
        }

        public Task<IEnumerable<Product>> GetAllAsync() =>
            Task.FromResult<IEnumerable<Product>>(_products.Values.OrderBy(p => p.Id).ToList());

        public Task<Product?> GetByIdAsync(int id) =>
            Task.FromResult<Product?>(_products.TryGetValue(id, out var product) ? product : null);

        public Task<Product> AddAsync(Product product) => Task.FromResult(Insert(product));

        public Task<bool> UpsertAsync(Product product)
        {
            var created = !_products.ContainsKey(product.Id);
            _products[product.Id] = product;

            // A PUT can create an Id above the sequence; keep the sequence ahead of it
            // so a later POST cannot hand out an Id that is already taken.
            if (created)
            {
                AdvanceIdSequenceTo(product.Id);
            }

            return Task.FromResult(created);
        }

        public Task<bool> RemoveAsync(int id) => Task.FromResult(_products.TryRemove(id, out _));

        private Product Insert(Product product)
        {
            product.Id = Interlocked.Increment(ref _lastId);
            _products[product.Id] = product;
            return product;
        }

        private void AdvanceIdSequenceTo(int id)
        {
            int current;
            while ((current = Volatile.Read(ref _lastId)) < id)
            {
                if (Interlocked.CompareExchange(ref _lastId, id, current) == current)
                {
                    return;
                }
            }
        }
    }
}
