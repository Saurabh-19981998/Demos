// ProductService/Services/ProductDataStore.cs
using _20_MicroservicesDemo.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductService.Services
{
    public class ProductDataStore
    {
        private readonly List<Product> _products;

        public ProductDataStore()
        {
            _products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Price = 1200.00m, Stock = 100 },
                new Product { Id = 2, Name = "Mouse", Price = 25.00m, Stock = 500 },
                new Product { Id = 3, Name = "Keyboard", Price = 75.00m, Stock = 200 },
                new Product { Id = 4, Name = "Monitor", Price = 300.00m, Stock = 75 }
            };
        }

        public Task<Product?> GetProductByIdAsync(int id)
        {
            return Task.FromResult(_products.FirstOrDefault(p => p.Id == id));
        }

        public Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return Task.FromResult<IEnumerable<Product>>(_products);
        }
    }
}