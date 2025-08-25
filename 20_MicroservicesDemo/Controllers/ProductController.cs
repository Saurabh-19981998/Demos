// ProductService/Controllers/ProductsController.cs
using _20_MicroservicesDemo.Models;
using Microsoft.AspNetCore.Mvc;
using ProductService.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace _20_MicroservicesDemo.Controllers
{
    [ApiController]
    [Route("[controller]")] // Base route: /products
    public class ProductsController : ControllerBase
    {
        private readonly ProductDataStore _productDataStore;

        public ProductsController(ProductDataStore productDataStore)
        {
            _productDataStore = productDataStore;
        }

        // GET /products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            var products = await _productDataStore.GetAllProductsAsync();
            return Ok(products);
        }

        // GET /products/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProductById(int id)
        {
            var product = await _productDataStore.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound(); // HTTP 404
            }
            return Ok(product); // HTTP 200 with product data
        }
    }
}