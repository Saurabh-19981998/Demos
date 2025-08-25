// ProductCatalogAPI/Controllers/ProductsController.cs
using Microsoft.AspNetCore.Mvc;
using ProductCatalogAPI.Data;
using ProductCatalogAPI.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductCatalogAPI.Controllers
{
    [ApiController]
    [Route("[controller]")] // Base route: /Products
    public class ProductsController : ControllerBase
    {
        private readonly ProductContext _productContext;

        public ProductsController(ProductContext productContext)
        {
            _productContext = productContext;
        }


        //1. Specific type
        [HttpGet] // GET /Products
        public List<Product> Get()
        {
            // This action always returns a list of products, even if empty.
            // No error conditions handled *within this action*.
            return _productContext.Products.OrderBy(p => p.Name).ToList();
        }


        //2. IEnumerable and IAsyncEnumberable

        // Synchronous action returning IEnumerable<Product>
        [HttpGet("syncsale")] // GET /Products/syncsale
        public IEnumerable<Product> GetOnSaleProducts()
        {
            // Simulates fetching all products first, then iterating to find sale items
            // For large datasets, _productContext.Products.ToList() might load all into memory
            // but the yield return still processes them one by one.
            // The framework will *buffer* this entire result before sending with Newtonsoft.Json/XML.
            // With System.Text.Json, it might stream due to yield, but IAsyncEnumerable is preferred for guarantee.
            var products = _productContext.Products.OrderBy(p => p.Name).ToList();

            foreach (var product in products)
            {
                if (product.IsOnSale)
                {
                    yield return product; // Lazy evaluation
                }
            }
        }

        // Asynchronous action returning IAsyncEnumerable<Product>
        [HttpGet("asyncsale")] // GET /Products/asyncsale
        public async IAsyncEnumerable<Product> GetOnSaleProductsAsync()
        {
            // Simulate an async data source for streaming
            // In a real app, _productContext.Products.AsAsyncEnumerable() would come from EF Core
            var products = _productContext.Products.OrderBy(p => p.Name).AsEnumerable();

             foreach (var product in products) // Asynchronous iteration
            {
                if (product.IsOnSale)
                {
                    yield return product; // Lazy evaluation and streaming
                }
            }
        }


        //4. IResult

        [HttpPatch]
        [ProducesResponseType<Product>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IResult GetById(int id)
        {
            var product = _productContext.Products.Find(p => p.Id == id);
            return product == null ? Results.NotFound() : Results.Ok(product);
        }

       
    }
}