using Microsoft.AspNetCore.Mvc;

namespace MVCRouting.Controllers
{
    [Route("api/NewProduct/[controller]")]
    public class ProductsController : Controller
    {
        [Route("Products")]
        public IActionResult GetProducts()
        {
            return View();
        }
    }
}
