using Microsoft.AspNetCore.Mvc;

namespace _63_DesignPattern_Creation_Singleton.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        [HttpGet("config")]
        public IActionResult GetConfig()
        {
            // Get the single instance of the ConfigurationManager.
            var config = ConfigurationManager.GetInstance();

            // Access the settings from the single instance.
            var apiUrl = config.Settings["ApiUrl"];
            var apiKey = config.Settings["ApiKey"];

            // This will print "ConfigurationManager: Loading settings..." only once,
            // no matter how many times this endpoint is called.
            return Ok(new { ApiUrl = apiUrl, ApiKey = apiKey });
        }
    }
}
