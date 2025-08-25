using _24_DI_Demo_1.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace _24_DI_Demo_1.Controllers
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
        private readonly IMessageSender _messageSender;

        public WeatherForecastController(ILogger<WeatherForecastController> logger,
            IMessageSender messageSender )
        {
            _logger = logger;
            _messageSender = messageSender;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {

            var context = HttpContext.Session.Id;
            HttpContext.Session.Get(context);
            _messageSender.SendMessage("admin@example.com", "Weather forecast accessed!");
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }
}
