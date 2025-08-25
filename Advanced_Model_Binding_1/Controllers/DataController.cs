using Advanced_Model_Binding_1.Model;
using Microsoft.AspNetCore.Mvc;

namespace Advanced_Model_Binding_1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DataController : ControllerBase
    {
        // Endpoint for binding the Person record

        [HttpPost("person")]
        public IActionResult CreatePerson([FromForm] Person person)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok($"Person Created: {person.Name}, {person.Age}");
        }

        // Endpoint for binding a dictionary
        [HttpPost("dictionary")]
        public IActionResult ProcessDictionary([FromForm] Dictionary<string, int> productQuantities)
        {
            if (productQuantities == null || productQuantities.Count == 0)
            {
                return BadRequest("No data provided.");
            }

            string result = string.Join(", ", productQuantities.Select(kv => $"{kv.Key}={kv.Value}"));
            return Ok($"Received the following products: {result}");
        }
    }
}
