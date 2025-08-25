namespace _54_CachingDemoApi.Services
{
    public interface IProductService
    {
       List<Product> GetProductsAsync();
    }
    public class ProductService : IProductService
    {

        public List<Product> GetProductsAsync()
        {
            //Task.Delay(5000);

            return new List<Product>
            {   
                new Product { Id = 1, Name= "Laptop", Price = 120000},
                new Product { Id = 2, Name= "Mouse", Price = 120},
                new Product { Id = 3, Name= "Keyboard", Price = 630}
            };

        }
    }
}
