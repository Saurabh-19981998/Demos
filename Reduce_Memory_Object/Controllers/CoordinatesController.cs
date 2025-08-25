using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Reduce_Memory_Object.Models;
using Reduce_Memory_Object.Services;

namespace Reduce_Memory_Object.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoordinatesController : ControllerBase
    {
        private readonly DistanceCalculatorService _calculator;

        public CoordinatesController(DistanceCalculatorService calculator)
        {
            _calculator = calculator;
        }

        [HttpPost("find-nearest")]
        public IActionResult FindNearest([FromBody] Coordinate[] points)
        {
            // The reference point is hardcoded for this example.
            var referencePoint = new Coordinate(10, 10);

            // The `points` array from the request is passed by reference to the method below.
            // When we use a loop with 'in var point', we are also
            // iterating over the array by read-only reference.
            Coordinate nearestPoint = _calculator.FindNearest(in referencePoint, in points);

            return Ok(nearestPoint);
        }
    }
}
