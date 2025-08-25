using Microsoft.AspNetCore.Mvc;

namespace _31_ErrorHandling.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ErroDemoController : ControllerBase
    {
       

        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<ErroDemoController> _logger;

        public ErroDemoController(ILogger<ErroDemoController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<ErrorDemo> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new ErrorDemo
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        [HttpGet("Throw")]
        public IActionResult Throw()
        {
            throw new Exception("This is sample exception from API");
        }

        [HttpGet("DivideByZero")]
        public IActionResult DivideByZero()
        {
            int numerator = 10;
            int denominator = 0;
            int result = numerator / denominator; // This will throw a DivideByZeroException
            return Ok($"Result: {result}");
        }

    }
}
