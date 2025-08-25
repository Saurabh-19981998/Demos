namespace _23_MethodsAdvanced.Services
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }

    public class ProductService
    {
        private List<Product> _products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop Pro", Description = "High-performance laptop.", Price = 120000.00M, Stock = 50 },
                new Product { Id = 2, Name = "Gaming Mouse", Description = "Ergonomic gaming mouse.", Price = 2500.00M, Stock = 200 },
                new Product { Id = 3, Name = "Mechanical Keyboard", Description = "RGB mechanical keyboard.", Price = 7000.00M, Stock = 100 },
                new Product { Id = 4, Name = "4K Monitor", Description = "27-inch 4K UHD monitor.", Price = 35000.00M, Stock = 75 },
                new Product { Id = 5, Name = "Webcam HD", Description = "Full HD webcam for streaming.", Price = 1500.00M, Stock = 300 }
            };

        // Async Method: Simulate fetching product data from a slow database
        public async Task<Product?> GetProductByIdAsync(int id)
        {
            Console.WriteLine($"Simulating database call for product ID: {id}...");
            await Task.Delay(1500); // Simulate network/DB latency (1.5 seconds)
            Console.WriteLine($"Database call for product ID: {id} completed.");
            return _products.FirstOrDefault(p => p.Id == id);
        }

        // Method returning a tuple (named elements)
        public (string Name, decimal Price, int Stock)? GetProductSummary(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return null;
            }
            // Return tuple literal with named elements
            return (Name: product.Name, Price: product.Price, Stock: product.Stock);
        }

        // Iterator Method: For paginated product display
        public IEnumerable<Product> GetProductsPaginated(int pageNumber, int pageSize)
        {
            if (pageNumber <= 0 || pageSize <= 0)
            {
                yield break; // Exit if invalid page/size
            }

            var startIndex = (pageNumber - 1) * pageSize;
            var endIndex = startIndex + pageSize;

            for (int i = startIndex; i < endIndex && i < _products.Count; i++)
            {
                yield return _products[i]; // Yield one product at a time
            }
        }

        // Async Iterator (C# 8.0+): For streaming product updates
        public async IAsyncEnumerable<Product> StreamProductUpdatesAsync()
        {
            foreach (var product in _products)
            {
                await Task.Delay(100); // Simulate processing/streaming delay
                Console.WriteLine($"Streaming: {product.Name}");
                yield return product;
            }
        }
    }
}
