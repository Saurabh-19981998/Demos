using Microsoft.AspNetCore.Mvc;

namespace _16_Nullable_WebApiDemo.Controllers
{

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // Non-nullable, initialized to avoid warning
        public string? Description { get; set; } // Nullable property
    }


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

        [HttpGet("demo-nullable")]
        public IActionResult DemoNullable()
        {
            Product p1 = new Product { Id = 1, Name = "Laptop" };
            p1.Name = null; // WARNING: CS8600 - Converting null literal to non-nullable type.

            Product p2 = new Product { Id = 2, Name = "Mouse", Description = null }; // OK, Description is nullable

            Product p3 = new Product { Id = 3, Name = "Keyboard" };
             //string? maybeDescription = GetPotentiallyNullString(); // Assume this method exists elsewhere
            // p3.Name = maybeDescription; // WARNING: CS8601 - Possible null assigned to non-nullable.

            // Using the null-forgiving operator:
            string? nullableString = GetPotentiallyNullString();
            string nonNullableString = nullableString!; // NO WARNING: "I know it's not null here!"

            return Ok(new
            {
                Product1 = p1,
                Product2 = p2,
                Product3Name = p3.Name,
                NonNullableString = nonNullableString
            });
        }

        private string? GetPotentiallyNullString()
        {
            return Random.Shared.Next(0, 2) == 0 ? "Not Null!" : null;
        }
    }
}
