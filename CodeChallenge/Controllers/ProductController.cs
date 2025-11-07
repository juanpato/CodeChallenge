using CodeChallenge.Interface;
using CodeChallenge.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeChallenge.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private List<Product> _dbContext = new List<Product>() {
            new (1, "Test1", "Test1", 1),
            new (2, "Test2", "Test2", 2),
            new (3, "Test3", "Test3", 3),
            new (4, "Test4", "Test4", 4),
            new (5, "Test5", "Test5", 5)
        };

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IEnumerable<Product>> GetProducts()
        {
            return await _productService.GetProducts(_dbContext);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductsById(int id)
        {
            var result = await _productService.GetProductById(id, _dbContext);
            if (result == null)
                return NotFound();
            return Ok(result);
        }
        [HttpPost()]
        public async Task<IActionResult> AddProduct(Product newProduct)
        {
            if (ModelState.IsValid)
            {
                await _productService.AddProduct(newProduct, _dbContext);
                return Ok(newProduct);
            }
            else return BadRequest();
        }
        [HttpPut()]
        public async Task<IActionResult> UpsertProduct(Product newProduct)
        {
            if (ModelState.IsValid)
            {
                await _productService.UpdateProduct(newProduct, _dbContext);
                return Ok(newProduct);
            }
            else return BadRequest();
        }
        [HttpDelete()]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var productToDelete = await _productService.DeleteProduct(id, _dbContext);
            if (productToDelete == null)
                return NotFound();

            return Ok(productToDelete);
        }
    }
}
