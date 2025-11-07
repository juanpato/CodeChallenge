using CodeChallenge.Interface;
using CodeChallenge.Models;
using System.Collections.Generic;

namespace CodeChallenge.Service
{
    public class ProductService : IProductService
    {
        public async Task<Product> AddProduct(Product newProduct,List<Product> _dbContext)
        {
            await Task.Delay(20);
            _dbContext.Add(newProduct);
            return newProduct;
        }

        public async Task<Product> DeleteProduct(int id, List<Product> _dbContext)
        {
            await Task.Delay(20);
            var productDeleted = _dbContext.Where(p => p.Id == id).FirstOrDefault();
            if (productDeleted != null)
            {
                _dbContext.Remove(productDeleted);
            }

            return null;
        }

        public async Task<Product> GetProductById(int id, List<Product> _dbContext)
        {
            await Task.Delay(20);
            var result = _dbContext.Where(p => p.Id == id).FirstOrDefault();
            return result;
        }

        public async Task<IEnumerable<Product>> GetProducts(List<Product> _dbContext)
        {
            await Task.Delay(20);
            return _dbContext;
        }

        public async Task<Product> UpdateProduct(Product upsertProduct, List<Product> _dbContext)
        {
            await Task.Delay(20);
            var existingProduct = _dbContext.Where(p => p.Id == upsertProduct.Id).FirstOrDefault();
            if (existingProduct == null)
            {
                _dbContext.Add(upsertProduct);
            }
            else
            {
                //update existing product
                existingProduct = upsertProduct;
            }
            return upsertProduct;
        }
    }
}
