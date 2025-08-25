using _54_CachingDemoApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace _54_CachingDemoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IMemoryCache _cache;

        public ProductsController(IProductService productService, IMemoryCache cache)
        {
            _productService = productService;
            _cache = cache;
        }

        [HttpGet]
        public IActionResult GetProducts()
        {
            string cacheKey = "products";

            //Cache Aside pattern- Cache hit
            if(_cache.TryGetValue(cacheKey, out List<Product> cachedProducts))
            {
                //cache hit : Return the data
                return Ok(cachedProducts);
            }
                //cache miss
                var products = _productService.GetProductsAsync();
                

                var cacheEntryOptions = new MemoryCacheEntryOptions()
               .SetSlidingExpiration(TimeSpan.FromDays(30)) // Expires if not accessed for 30s
               .SetAbsoluteExpiration(TimeSpan.FromMinutes(30)); // Will expire after 5 mins max

                //store data in cache
                _cache.Set(cacheKey, products, cacheEntryOptions);

                return Ok(products);
        }
    }
}
