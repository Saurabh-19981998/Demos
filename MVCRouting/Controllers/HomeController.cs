using Microsoft.AspNetCore.Mvc;

namespace MVCRouting.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
