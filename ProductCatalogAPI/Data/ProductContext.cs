using ProductCatalogAPI.Models;

namespace ProductCatalogAPI.Data
{
    public class ProductContext
    {
        public List<Product> Products { get; set; }

        public ProductContext()
        {
            Products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Price = 1200.00m, IsOnSale = false },
                new Product { Id = 2, Name = "Mouse", Price = 25.00m, IsOnSale = true },
                new Product { Id = 3, Name = "Keyboard", Price = 75.00m, IsOnSale = false },
                new Product { Id = 4, Name = "Monitor", Price = 300.00m, IsOnSale = true }
            };
        }

        public async IAsyncEnumerable<Product> AsAsyncEnumerable() // Simulate EF Core's AsAsyncEnumerable
        {
            foreach (var product in Products)
            {
                await Task.Delay(50); // Simulate async operation for each item
                yield return product;
            }
        }

        public Task<List<Product>> ToListAsync() // Simulate EF Core's ToListAsync
        {
            return Task.FromResult(Products);
        }

        public Task<Product?> FindAsync(int id) // Simulate EF Core's FindAsync
        {
            return Task.FromResult(Products.FirstOrDefault(p => p.Id == id));
        }

        public void Add(Product product)
        {
            product.Id = Products.Any() ? Products.Max(p => p.Id) + 1 : 1;
            Products.Add(product);
        }

        public Task SaveChangesAsync()
        {
            return Task.CompletedTask; // Simulate saving changes
        }
    }
}
