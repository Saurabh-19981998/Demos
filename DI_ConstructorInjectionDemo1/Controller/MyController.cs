using Microsoft.AspNetCore.Mvc;

namespace DI_ConstructorInjectionDemo1.Controller
{

    public class MyController : ControllerBase
    {
        private readonly ILogger<MyController> _logger;
        public MyController(ILogger<MyController> logger)
        {
            _logger = logger;
        }
        public string Index()
        {
            _logger.LogInformation("");
            return "Hello";
        }
    }
}
