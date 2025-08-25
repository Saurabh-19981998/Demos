using System.Text.Json;

namespace _21_OrderService_MicroServices.Clients
{
    // Define a simple ProductDto for communication
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
    public class ProductApiClient
    {
        HttpClient _httpClient;

        //constructor receives HttpCLienbt via DI
        public ProductApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ProductDto?> GetProductByIdAsync(int productId)
        {
            // This is the crucial part: calling the ProductService
            var response = await _httpClient.GetAsync($"products/{productId}");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                // Deserialize the JSON response from ProductService
                var product = JsonSerializer.Deserialize<ProductDto>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return product;
            }
            return null;
        }
    }
}
